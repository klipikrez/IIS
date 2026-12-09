using IIS_Backend.DTOs;
using IIS_Backend.Events;
using IIS_Backend.Services;
using StackExchange.Redis;
using System.Text.Json;

namespace IIS_API.HostedServices
{
    public class PretplatnaKartaQueueConsumer : BackgroundService
    {
        public const string CreateQueueName =
            "pretplatna_karta_create_queue";

        public const string ResultChannelPrefix =
            "pretplatna_karta_create_result:";

        private readonly IServiceScopeFactory _serviceScopeFactory;

        private readonly ILogger<PretplatnaKartaQueueConsumer> _logger;

        private readonly ISubscriber _subscriber;

        private readonly IDatabase _redisDatabase;

        public PretplatnaKartaQueueConsumer(
            IConnectionMultiplexer connectionMultiplexer,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<PretplatnaKartaQueueConsumer> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
            _subscriber = connectionMultiplexer.GetSubscriber();
            _redisDatabase = connectionMultiplexer.GetDatabase();
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            var channel = RedisChannel.Literal(CreateQueueName);

            var queue = await _subscriber.SubscribeAsync(channel);

            _logger.LogInformation(
                "PretplatnaKartaQueueConsumer pokrenut. " +
                "Sluša kanal {Channel}",
                CreateQueueName);

            try
            {
                while (!stoppingToken.IsCancellationRequested)
                {
                    var message = await queue.ReadAsync(stoppingToken);

                    if (message.Message.HasValue)
                    {
                        await ObradiZahtevAsync(message.Message);
                    }
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                // Normalno zaustavljanje servisa.
            }
            finally
            {
                await queue.UnsubscribeAsync();
            }
        }

        private async Task ObradiZahtevAsync(RedisValue message)
        {
            PretplatnaKartaCreateMessage? zahtev;

            try
            {
                zahtev =
                    JsonSerializer.Deserialize<PretplatnaKartaCreateMessage>(
                        message.ToString());
            }
            catch (JsonException ex)
            {
                _logger.LogError(
                    ex,
                    "Neispravna Redis poruka za kupovinu pretplatne karte.");

                return;
            }

            if (zahtev == null || zahtev.RequestId == Guid.Empty)
            {
                _logger.LogWarning(
                    "Primljen je neispravan zahtev za kupovinu.");

                return;
            }

            _logger.LogInformation(
                "Primljen zahtev za kupovinu: {RequestId}",
                zahtev.RequestId);

            PretplatnaKartaCreateResult rezultat;

            try
            {
                await using var scope =
                    _serviceScopeFactory.CreateAsyncScope();

                var service = scope.ServiceProvider
                    .GetRequiredService<PretplatnaKartaService>();

                rezultat = await service.CreateAsync(zahtev);

                if (rezultat.Success && rezultat.Karta != null)
                {
                    _logger.LogInformation(
                        "Pretplatna karta uspešno upisana u bazu. " +
                        "ID karte: {KartaId}, RequestId: {RequestId}",
                        rezultat.Karta.Id,
                        zahtev.RequestId);

                    await ObjaviDogadjajAsync(rezultat.Karta);
                }
                else
                {
                    _logger.LogWarning(
                        "Kupovina nije uspešna. " +
                        "RequestId: {RequestId}, Poruka: {Message}",
                        zahtev.RequestId,
                        rezultat.Message);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Greška prilikom obrade zahteva {RequestId}",
                    zahtev.RequestId);

                rezultat = new PretplatnaKartaCreateResult
                {
                    RequestId = zahtev.RequestId,
                    Success = false,
                    StatusCode = 500,
                    Message = "Došlo je do greške prilikom obrade kupovine.",
                    Karta = null
                };
            }

            try
            {
                var resultChannel = RedisChannel.Literal(
                    ResultChannelPrefix + zahtev.RequestId);

                var receivers = await _subscriber.PublishAsync(
                    resultChannel,
                    JsonSerializer.Serialize(rezultat));

                if (receivers == 0)
                {
                    _logger.LogWarning(
                        "Rezultat zahteva {RequestId} je poslat, " +
                        "ali nema aktivnog primaoca.",
                        zahtev.RequestId);
                }
                else
                {
                    _logger.LogInformation(
                        "Rezultat zahteva {RequestId} uspešno poslat.",
                        zahtev.RequestId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Greška prilikom slanja rezultata zahteva {RequestId}",
                    zahtev.RequestId);
            }
        }
        private async Task ObjaviDogadjajAsync(
    PretplatnaKartaDTO karta)
        {
            try
            {
                var eventData = new PretplatnaKartaCreatedEventData
                {
                    PretplatnaKartaId = karta.Id,

                    DatumKupovine = karta.DatumKupovine,
                    DatumPocetka = karta.DatumPocetka,
                    DatumIsteka = karta.DatumIsteka,

                    LinijaId = karta.LinijaId,
                    TipPretplateId = karta.TipPretplateId,
                    KategorijaPutnikaId = karta.KategorijaPutnikaId,

                    TrajanjeDana = karta.TrajanjeDana,

                    UkupnaCena = karta.UkupnaCena,
                    ValutaOznaka = karta.ValutaOznaka,

                    Status = karta.Status
                };

                var createdEvent = new PretplatnaKartaEvent
                {
                    EventType =
                        PretplatnaKartaEvent.PretplatnaKartaCreatedEventType,

                    EventDate = DateTime.Now,

                    Data = JsonSerializer.Serialize(eventData)
                };

                var streamId = await _redisDatabase.StreamAddAsync(
                    PretplatnaKartaEvent.StreamName,
                    new NameValueEntry[]
                    {
                new NameValueEntry(
                    "event",
                    JsonSerializer.Serialize(createdEvent))
                    });

                _logger.LogInformation(
                    "Dogadjaj PretplatnaKartaCreated za kartu {KartaId} " +
                    "upisan u Redis Stream. StreamId: {StreamId}",
                    karta.Id,
                    streamId);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Greska prilikom slanja dogadjaja za kartu {KartaId}",
                    karta.Id);
            }
        }
    }
}