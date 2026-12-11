using IIS_A2_Backend.Events;
using IIS_A2_Backend.Models;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;

namespace IIS_A2_Backend.HostedServices
{
    public class RezervacijaEventConsumer : BackgroundService
    {
        private const string GroupName = "a2_rezervacije_group";
        private const string ConsumerName = "a2_rezervacije_consumer";

        private readonly IDatabase _redis;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<RezervacijaEventConsumer> _logger;

        public RezervacijaEventConsumer(
            IConnectionMultiplexer connectionMultiplexer,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<RezervacijaEventConsumer> logger)
        {
            _redis = connectionMultiplexer.GetDatabase();
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var streamName = RezervacijaEvent.StreamName;

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await KreirajConsumerGroupAsync();

                    _logger.LogInformation(
                        "RezervacijaEventConsumer pokrenut. Cita Redis Stream: {StreamName}",
                        streamName);

                    while (!stoppingToken.IsCancellationRequested)
                    {
                        // Ponovna obrada prethodno preuzetih, a nepotvrdjenih poruka.
                        var pendingMessages = await _redis.StreamReadGroupAsync(
                            streamName, GroupName, ConsumerName, "0-0", count: 10);

                        foreach (var message in pendingMessages)
                            await ObradiDogadjajAsync(message, stoppingToken);

                        // Preuzimanje novih poruka.
                        var messages = await _redis.StreamReadGroupAsync(
                            streamName, GroupName, ConsumerName, ">", count: 10);

                        foreach (var message in messages)
                            await ObradiDogadjajAsync(message, stoppingToken);

                        await Task.Delay(1000, stoppingToken);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Greska prilikom citanja Redis Stream-a za rezervacije.");
                    await Task.Delay(5000, stoppingToken);
                }
            }
        }

        private async Task KreirajConsumerGroupAsync()
        {
            try
            {
                await _redis.StreamCreateConsumerGroupAsync(
                    RezervacijaEvent.StreamName,
                    GroupName,
                    "0-0",
                    createStream: true);
            }
            catch (RedisServerException ex) when (ex.Message.Contains("BUSYGROUP"))
            {
                _logger.LogInformation("Redis Consumer Group vec postoji: {GroupName}", GroupName);
            }
        }

        private async Task ObradiDogadjajAsync(
            StreamEntry entry,
            CancellationToken stoppingToken)
        {
            try
            {
                var eventValue = entry.Values
                    .FirstOrDefault(x => x.Name == "event")
                    .Value;

                if (!eventValue.HasValue)
                {
                    _logger.LogWarning("Redis poruka {StreamId} nema event polje.", entry.Id);
                    return;
                }

                var dogadjaj = JsonSerializer.Deserialize<RezervacijaEvent>(eventValue.ToString());

                if (dogadjaj == null)
                {
                    _logger.LogWarning("Neispravan dogadjaj: {StreamId}", entry.Id);
                    return;
                }

                if (dogadjaj.EventType != RezervacijaEvent.RezervacijaCreatedEventType)
                {
                    _logger.LogWarning("Nepodrzan tip dogadjaja rezervacije: {EventType}", dogadjaj.EventType);
                    return;
                }

                await ObradiKreiranuRezervacijuAsync(dogadjaj.Data, stoppingToken);

                await _redis.StreamAcknowledgeAsync(
                    RezervacijaEvent.StreamName, GroupName, entry.Id);

                _logger.LogInformation("Dogadjaj rezervacije uspesno obradjen. StreamId: {StreamId}", entry.Id);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Greska prilikom obrade dogadjaja rezervacije {StreamId}", entry.Id);
                // Poruka ostaje pending i bice ponovo obradjena.
            }
        }

        private async Task ObradiKreiranuRezervacijuAsync(
            string data,
            CancellationToken stoppingToken)
        {
            var rezervacija = JsonSerializer.Deserialize<RezervacijaCreatedEventData>(data);

            if (rezervacija == null || rezervacija.RezervacijaId <= 0)
                throw new InvalidOperationException("Podaci rezervacije nisu ispravni.");

            if (string.IsNullOrEmpty(rezervacija.EmailPutnika))
                throw new InvalidOperationException("Email putnika mora biti popunjen.");

            await using var scope = _serviceScopeFactory.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<Context>();

            // Idempotentnost: isti dogadjaj ne sme napraviti dupli zapis.
            var postoji = await context.KreiraneRezervacije.AnyAsync(
                x => x.RezervacijaId == rezervacija.RezervacijaId,
                stoppingToken);

            if (postoji)
            {
                _logger.LogInformation(
                    "Rezervacija {RezervacijaId} vec postoji u A2 bazi.",
                    rezervacija.RezervacijaId);
                return;
            }

            var zapis = new KreiranaRezervacija
            {
                RezervacijaId = rezervacija.RezervacijaId,
                DatumKreiranja = rezervacija.DatumKreiranja,
                EmailPutnika = rezervacija.EmailPutnika,
                UkupnaCena = rezervacija.UkupnaCena,
                Status = rezervacija.Status,
                PolazakId = rezervacija.PolazakId,
                DatumEvidentiranja = DateTime.Now
            };

            context.KreiraneRezervacije.Add(zapis);
            await context.SaveChangesAsync(stoppingToken);

            _logger.LogInformation(
                "Rezervacija {RezervacijaId} uspesno evidentirana u A2 bazi.",
                rezervacija.RezervacijaId);
        }
    }
}
