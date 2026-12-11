using IIS_API.Domain.Events;
using IIS_Backend;
using IIS_Backend.DTOs;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Data;
using System.Text.Json;
using ZeleznicaAPI.Controllers;
using ZeleznicaAPI.Models;

namespace IIS_API.HostedServices
{
    public class RezervacijaQueueConsumer : BackgroundService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ILogger<RezervacijaQueueConsumer> _logger;
        private readonly IDatabase _redisDatabase;
        private readonly ISubscriber _subscriber;

        public RezervacijaQueueConsumer(
            IConnectionMultiplexer connectionMultiplexer,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<RezervacijaQueueConsumer> logger)
        {
            _serviceScopeFactory = serviceScopeFactory;
            _logger = logger;
            _redisDatabase = connectionMultiplexer.GetDatabase();
            _subscriber = connectionMultiplexer.GetSubscriber();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Rezervacija worker pokrenut; čeka poruke u Redis listi {Queue}",
                RezervacijaController.RezervacijaCreateQueueName);

            while (!stoppingToken.IsCancellationRequested)
            {
                RedisValue message;
                try
                {
                    message = await _redisDatabase.ListLeftPopAsync(
                        RezervacijaController.RezervacijaCreateQueueName);
                }
                catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogError(ex, "Greška pri čitanju queue-a za rezervacije.");
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                    continue;
                }

                if (!message.HasValue)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(250), stoppingToken);
                    continue;
                }

                await ObradiZahtevAsync(message, stoppingToken);
            }
        }

        private async Task ObradiZahtevAsync(RedisValue message, CancellationToken stoppingToken)
        {
            RezervacijaCreateMessage? zahtev;
            try
            {
                zahtev = JsonSerializer.Deserialize<RezervacijaCreateMessage>(message.ToString());
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Neispravna poruka u queue-u za rezervacije.");
                return;
            }

            if (zahtev?.Podaci is null || string.IsNullOrWhiteSpace(zahtev.KodRezervacije))
            {
                _logger.LogWarning("Queue sadrži nepotpun zahtev za rezervaciju.");
                return;
            }

            try
            {
                await using var scope = _serviceScopeFactory.CreateAsyncScope();
                var context = scope.ServiceProvider.GetRequiredService<Context>();

                await using var tx = await context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    stoppingToken);

                var existing = await context.Rezervacije
                    .FirstOrDefaultAsync(r => r.KodRezervacije == zahtev.KodRezervacije, stoppingToken);
                if (existing is not null)
                {
                    await tx.CommitAsync(stoppingToken);
                    await _redisDatabase.StringSetAsync(
                        RezervacijaController.RezervacijaStatusKeyPrefix + zahtev.KodRezervacije,
                        existing.Status,
                        TimeSpan.FromDays(30));
                    return;
                }

                var dto = zahtev.Podaci;
                var ids = dto.MestoIds?.Distinct().ToList() ?? new List<int>();
                var polazak = await context.Polasci
                    .Include(p => p.Linija).ThenInclude(l => l.VrstaLinije)
                    .FirstOrDefaultAsync(p => p.Id == dto.PolazakId, stoppingToken);
                var cenovnik = await context.Cenovnici
                    .Include(c => c.KategorijaPutnika)
                    .Include(c => c.Valuta)
                    .FirstOrDefaultAsync(c => c.Id == dto.CenovnikId, stoppingToken);
                var promocija = dto.PromocijaId.HasValue
                    ? await context.Promocije
                        .Include(p => p.Linije)
                        .FirstOrDefaultAsync(p => p.Id == dto.PromocijaId.Value, stoppingToken)
                    : null;

                if (polazak is null || cenovnik is null ||
                    (dto.PromocijaId.HasValue && promocija is null))
                {
                    await tx.RollbackAsync(stoppingToken);
                    await _redisDatabase.StringSetAsync(
                        RezervacijaController.RezervacijaStatusKeyPrefix + zahtev.KodRezervacije,
                        "Odbijena",
                        TimeSpan.FromDays(30));
                    _logger.LogWarning(
                        "Rezervacija {Kod} odbijena: nedostaje polazak, cenovnik ili promocija.",
                        zahtev.KodRezervacije);
                    return;
                }

                var idsAreValid = ids.Count > 0 &&
                    ids.Count == dto.MestoIds.Count &&
                    ids.All(id => id > 0) &&
                    string.Join(", ", ids).Length <= 100;
                var datumPutovanja = polazak.VremePolaska.Date;
                var cenovnikIsValid = cenovnik.LinijaId == polazak.LinijaId &&
                    cenovnik.Status == "Aktivan" &&
                    cenovnik.TipPretplateId is null &&
                    cenovnik.DatumVazenjaOd <= datumPutovanja &&
                    (cenovnik.DatumVazenjaDo is null || cenovnik.DatumVazenjaDo >= datumPutovanja) &&
                    cenovnik.KategorijaPutnika.Status == "Aktivan" &&
                    cenovnik.Valuta.Status == "Aktivan";
                var promocijaIsValid = !dto.PromocijaId.HasValue ||
                    (promocija!.Status == "Aktivan" &&
                     promocija.DatumOd < datumPutovanja.AddDays(1) &&
                     promocija.DatumDo >= datumPutovanja &&
                     promocija.Linije.Any(l => l.LinijaId == polazak.LinijaId));

                var zauzetaMesta = await context.Rezervacije
                    .Where(r => r.PolazakId == polazak.Id && r.Status == "Aktivna")
                    .Select(r => r.RezervisanaMesta)
                    .ToListAsync(stoppingToken);
                var zauzetaMestaIds = new HashSet<int>(RazdvojiMesta(polazak.zauzetaMesta ?? string.Empty));
                zauzetaMestaIds.UnionWith(zauzetaMesta.SelectMany(RazdvojiMesta));
                var seatConflict = ids.Any(zauzetaMestaIds.Contains);


                _logger.LogInformation("Provera idsAreValid: {Result}", idsAreValid);

                _logger.LogInformation("Provera polazak.Status == Aktivan: {Result}",
                    polazak.Status == "Aktivan");

                _logger.LogInformation("Provera polazak.Linija.Status == Aktivan: {Result}",
                    polazak.Linija.Status == "Aktivan");

                _logger.LogInformation("Provera polazak.Linija.VrstaLinije.Status == Aktivan: {Result}",
                    polazak.Linija.VrstaLinije.Status == "Aktivan");

                _logger.LogInformation("Provera polazak.Linija.VrstaLinije.Naziv != Međunarodna: {Result}",
                    polazak.Linija.VrstaLinije.Naziv != "Međunarodna");

                _logger.LogInformation("Provera polazak.VremePolaska > DateTime.Now: {Result}",
                    polazak.VremePolaska > DateTime.Now);

                _logger.LogInformation("Provera cenovnikIsValid: {Result}", cenovnikIsValid);

                _logger.LogInformation("Provera promocijaIsValid: {Result}", promocijaIsValid);

                _logger.LogInformation("Provera !seatConflict: {Result}", !seatConflict);

                var isValid = idsAreValid &&
                    polazak.Status == "Aktivan" &&
                    polazak.Linija.Status == "Aktivan" &&
                    polazak.Linija.VrstaLinije.Status == "Aktivan" &&
                    polazak.Linija.VrstaLinije.Naziv != "Međunarodna" &&
                    polazak.VremePolaska > DateTime.Now &&
                    cenovnikIsValid &&
                    promocijaIsValid &&
                    !seatConflict;


                var procenatPopusta = promocijaIsValid ? promocija?.ProcenatPopusta ?? 0 : 0;
                var cenaPoOsobi = cenovnik.Cena;
                var ukupnaCena = decimal.Round(
                    cenaPoOsobi * ids.Count * (100 - procenatPopusta) / 100,
                    2,
                    MidpointRounding.AwayFromZero);
                var reservation = new Rezervacija
                {
                    KodRezervacije = zahtev.KodRezervacije,
                    DatumKreiranja = DateTime.Now,
                    Status = isValid ? "Aktivna" : "Odbijena",
                    ImePutnika = dto.ImePutnika.Trim(),
                    PrezimePutnika = dto.PrezimePutnika.Trim(),
                    Email = dto.Email.Trim().ToLowerInvariant(),
                    BrojPutnika = Math.Max(ids.Count, 1),
                    UkupnaCena = ukupnaCena,
                    CenaPoOsobi = cenaPoOsobi,
                    ProcenatPopusta = procenatPopusta,
                    PolazakId = polazak.Id,
                    CenovnikId = cenovnik.Id,
                    PromocijaId = promocija?.Id,
                    RezervisanaMesta = ids.Count == 0 ? "-" : string.Join(", ", ids)
                };

                context.Rezervacije.Add(reservation);
                await context.SaveChangesAsync(stoppingToken);
                await tx.CommitAsync(stoppingToken);

                await _redisDatabase.StringSetAsync(
                    RezervacijaController.RezervacijaStatusKeyPrefix + zahtev.KodRezervacije,
                    reservation.Status,
                    TimeSpan.FromDays(30));

                _logger.LogInformation(
                    "Rezervacija {Kod} obrađena sa statusom {Status}.",
                    reservation.KodRezervacije,
                    reservation.Status);

                await ObjaviDogadjajAsync(reservation, stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(ex, "Greška pri obradi rezervacije {Kod}; vraćam zahtev u queue.", zahtev.KodRezervacije);
                try
                {
                    await _redisDatabase.ListRightPushAsync(
                        RezervacijaController.RezervacijaCreateQueueName,
                        message);
                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
                catch (Exception retryException) when (!stoppingToken.IsCancellationRequested)
                {
                    _logger.LogError(
                        retryException,
                        "Nije moguće vratiti rezervaciju {Kod} u queue.",
                        zahtev.KodRezervacije);
                }
            }
        }

        private static IEnumerable<int> RazdvojiMesta(string mesta) =>
            mesta.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(value => int.TryParse(value, out var id) ? id : 0)
                .Where(id => id > 0);

        private async Task ObjaviDogadjajAsync(
            Rezervacija reservation,
            CancellationToken stoppingToken)
        {
            var createdEvent = new RezervacijaEvent
            {
                EventDate = DateTime.Now,
                EventType = RezervacijaEvent.RezervacijaCreatedEventType,
                Data = JsonSerializer.Serialize(new RezervacijaCreatedEventData
                {
                    RezervacijaId = reservation.Id,
                    DatumKreiranja = reservation.DatumKreiranja,
                    EmailPutnika = reservation.Email,
                    UkupnaCena = reservation.UkupnaCena,
                    Status = reservation.Status,
                    PolazakId = reservation.PolazakId

                })
            };
            var serializedEvent = JsonSerializer.Serialize(createdEvent);

            try
            {
                var streamId = await _redisDatabase.StreamAddAsync(
                    RezervacijaEvent.ChannelName,
                    new NameValueEntry[]
                    {
                        new NameValueEntry("event", serializedEvent)
                    });

                _logger.LogInformation(
                    "Dogadjaj RezervacijaCreated za rezervaciju {RezervacijaId} " +
                    "upisan u Redis Stream. StreamId: {StreamId}",
                    reservation.Id,
                    streamId);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(
                    ex,
                    "Rezervacija {Kod} je sačuvana, ali događaj nije upisan u Redis Stream.",
                    reservation.KodRezervacije);
            }

            try
            {
                var receivers = await _subscriber.PublishAsync(
                    RedisChannel.Literal(RezervacijaEvent.ChannelName),
                    serializedEvent);

                _logger.LogInformation(
                    "Dogadjaj RezervacijaCreated za rezervaciju {RezervacijaId} " +
                    "objavljen na Pub/Sub kanal. Broj primalaca: {Receivers}",
                    reservation.Id,
                    receivers);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogError(
                    ex,
                    "Rezervacija {Kod} je sačuvana, ali događaj nije objavljen na Pub/Sub kanalu.",
                    reservation.KodRezervacije);
            }
        }
    }
}
