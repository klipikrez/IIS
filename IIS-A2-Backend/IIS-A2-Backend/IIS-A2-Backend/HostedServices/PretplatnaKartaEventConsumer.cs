using IIS_A2_Backend.Events;
using IIS_A2_Backend.Models;
using StackExchange.Redis;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

namespace IIS_A2_Backend.HostedServices
{
    public class PretplatnaKartaEventConsumer : BackgroundService
    {
        private const string GroupName =
            "a2_pretplatne_karte_group";

        private const string ConsumerName =
            "a2_pretplatne_karte_consumer";

        private readonly IDatabase _redis;

        private readonly IServiceScopeFactory _serviceScopeFactory;

        private readonly ILogger<PretplatnaKartaEventConsumer> _logger;

        public PretplatnaKartaEventConsumer(
            IConnectionMultiplexer connectionMultiplexer,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<PretplatnaKartaEventConsumer> logger)
        {
            _redis = connectionMultiplexer.GetDatabase();
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            var streamName = PretplatnaKartaEvent.StreamName;

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await KreirajConsumerGroupAsync();

                    _logger.LogInformation(
                        "PretplatnaKartaEventConsumer pokrenut. " +
                        "Cita Redis Stream: {StreamName}",
                        streamName);

                    while (!stoppingToken.IsCancellationRequested)
                    {
                        // Prvo preuzimamo prethodno nepotvrdjene poruke.
                        var pendingMessages =
                            await _redis.StreamReadGroupAsync(
                                streamName,
                                GroupName,
                                ConsumerName,
                                "0-0",
                                count: 10);

                        foreach (var message in pendingMessages)
                        {
                            await ObradiDogadjajAsync(
                                message,
                                stoppingToken);
                        }

                        // Zatim preuzimamo nove poruke.
                        var messages =
                            await _redis.StreamReadGroupAsync(
                                streamName,
                                GroupName,
                                ConsumerName,
                                ">",
                                count: 10);

                        foreach (var message in messages)
                        {
                            await ObradiDogadjajAsync(
                                message,
                                stoppingToken);
                        }

                        await Task.Delay(1000, stoppingToken);
                    }
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Greska prilikom citanja Redis Stream-a.");

                    await Task.Delay(5000, stoppingToken);
                }
            }
        }

        private async Task KreirajConsumerGroupAsync()
        {
            try
            {
                await _redis.StreamCreateConsumerGroupAsync(
                    PretplatnaKartaEvent.StreamName,
                    GroupName,
                    "0-0",
                    createStream: true);

                _logger.LogInformation(
                    "Redis Consumer Group kreirana: {GroupName}",
                    GroupName);
            }
            catch (RedisServerException ex)
                when (ex.Message.Contains("BUSYGROUP"))
            {
                _logger.LogInformation(
                    "Redis Consumer Group vec postoji: {GroupName}",
                    GroupName);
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
                    _logger.LogWarning(
                        "Redis poruka {StreamId} nema event polje.",
                        entry.Id);

                    return;
                }

                var dogadjaj =
                    JsonSerializer.Deserialize<PretplatnaKartaEvent>(
                        eventValue.ToString());

                if (dogadjaj == null)
                {
                    _logger.LogWarning(
                        "Neispravan dogadjaj: {StreamId}",
                        entry.Id);

                    return;
                }

                switch (dogadjaj.EventType)
                {
                    case PretplatnaKartaEvent
                        .PretplatnaKartaCreatedEventType:

                        await ObradiKreiranuKartuAsync(
                            dogadjaj.Data,
                            stoppingToken);

                        break;

                    default:

                        _logger.LogWarning(
                            "Nepodrzan tip dogadjaja: {EventType}",
                            dogadjaj.EventType);

                        return;
                }

                // Potvrdjujemo poruku tek nakon uspesne obrade.
                await _redis.StreamAcknowledgeAsync(
                    PretplatnaKartaEvent.StreamName,
                    GroupName,
                    entry.Id);

                _logger.LogInformation(
                    "Dogadjaj uspesno obradjen. StreamId: {StreamId}",
                    entry.Id);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Greska prilikom obrade dogadjaja {StreamId}",
                    entry.Id);

                // Poruka ostaje nepotvrdjena.
                // Bice ponovo preuzeta u sledecem ciklusu.
            }
        }

        private async Task ObradiKreiranuKartuAsync(
            string data,
            CancellationToken stoppingToken)
        {
            var karta =
                JsonSerializer
                    .Deserialize<PretplatnaKartaCreatedEventData>(
                        data);

            if (karta == null || karta.PretplatnaKartaId <= 0)
            {
                throw new InvalidOperationException(
                    "Podaci pretplatne karte nisu ispravni.");
            }

            await using var scope =
                _serviceScopeFactory.CreateAsyncScope();

            var context = scope.ServiceProvider
                .GetRequiredService<Context>();

            // Provera da li je karta vec evidentirana.
            var postoji = await context.ProdatePretplatneKarte
                .AnyAsync(
                    x => x.PretplatnaKartaId ==
                         karta.PretplatnaKartaId,
                    stoppingToken);

            if (postoji)
            {
                _logger.LogInformation(
                    "Pretplatna karta {KartaId} vec postoji u A2 bazi.",
                    karta.PretplatnaKartaId);

                return;
            }

            var prodataKarta = new ProdataPretplatnaKarta
            {
                PretplatnaKartaId = karta.PretplatnaKartaId,

                DatumKupovine = karta.DatumKupovine,
                DatumPocetka = karta.DatumPocetka,
                DatumIsteka = karta.DatumIsteka,

                LinijaId = karta.LinijaId,
                TipPretplateId = karta.TipPretplateId,
                KategorijaPutnikaId = karta.KategorijaPutnikaId,

                TrajanjeDana = karta.TrajanjeDana,

                UkupnaCena = karta.UkupnaCena,
                ValutaOznaka = karta.ValutaOznaka,

                Status = karta.Status,

                DatumEvidentiranja = DateTime.Now
            };

            context.ProdatePretplatneKarte.Add(prodataKarta);

            await context.SaveChangesAsync(stoppingToken);

            _logger.LogInformation(
                "Pretplatna karta {KartaId} " +
                "uspesno evidentirana u A2 bazi.",
                karta.PretplatnaKartaId);
        }
    }
}
