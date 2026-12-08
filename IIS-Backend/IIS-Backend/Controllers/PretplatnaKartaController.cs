using IIS_API.HostedServices;
using IIS_Backend.DTOs;
using IIS_Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;

namespace IIS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PretplatnaKartaController : ControllerBase
    {
        private readonly Context _context;

        private readonly PretplatnaKartaService _service;

        private readonly ISubscriber _subscriber;

        private readonly ILogger<PretplatnaKartaController> _logger;

        public PretplatnaKartaController(
            Context context,
            PretplatnaKartaService service,
            IConnectionMultiplexer redisConnectionMultiplexer,
            ILogger<PretplatnaKartaController> logger)
        {
            _context = context;
            _service = service;
            _subscriber = redisConnectionMultiplexer.GetSubscriber();
            _logger = logger;
        }

        // GET: api/PretplatnaKarta/cena
        [HttpGet("cena")]
        public async Task<IActionResult> GetCena(
            [FromQuery] int linijaId,
            [FromQuery] int tipPretplateId,
            [FromQuery] int kategorijaPutnikaId,
            [FromQuery] DateTime? datumRodjenja)
        {
            var datumPocetka = DateTime.Today;

            var greska = await _service.ValidirajKategorijuPutnika(
                datumRodjenja,
                kategorijaPutnikaId,
                datumPocetka);

            if (greska != null)
            {
                return BadRequest(new
                {
                    message = greska
                });
            }

            var cenovnik = await _service.PronadjiCenovnik(
                linijaId,
                tipPretplateId,
                kategorijaPutnikaId,
                datumPocetka);

            if (cenovnik == null)
            {
                return NotFound(new
                {
                    message = "Ne postoji aktivan cenovnik za izabranu kombinaciju."
                });
            }

            var rezultat = await _service.ObracunajCenu(
                cenovnik,
                datumRodjenja!.Value,
                datumPocetka);

            if (rezultat == null)
            {
                return NotFound(new
                {
                    message = "Ne postoji aktivan osnovni cenovnik."
                });
            }

            return Ok(rezultat);
        }

        // POST: api/PretplatnaKarta
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] KreirajPretplatnuKartuDTO dto)
        {
            var zahtev = new PretplatnaKartaCreateMessage
            {
                RequestId = Guid.NewGuid(),
                DatumZahteva = DateTime.Now,
                Podaci = dto
            };

            var resultChannel = RedisChannel.Literal(
                PretplatnaKartaQueueConsumer.ResultChannelPrefix
                + zahtev.RequestId);

            var createChannel = RedisChannel.Literal(
                PretplatnaKartaQueueConsumer.CreateQueueName);

            ChannelMessageQueue? resultQueue = null;

            try
            {
                // Prvo se pretplaćujemo na kanal za rezultat.
                resultQueue = await _subscriber.SubscribeAsync(
                    resultChannel);

                // Zatim šaljemo zahtev za kupovinu.
                var receivers = await _subscriber.PublishAsync(
                    createChannel,
                    JsonSerializer.Serialize(zahtev));

                if (receivers == 0)
                {
                    return StatusCode(503, new
                    {
                        message = "Kupovina trenutno nije dostupna."
                    });
                }

                _logger.LogInformation(
                    "Zahtev za kupovinu poslat na Redis. " +
                    "RequestId: {RequestId}",
                    zahtev.RequestId);

                // Čekamo rezultat obrade najviše 15 sekundi.
                using var timeout =
                    CancellationTokenSource.CreateLinkedTokenSource(
                        HttpContext.RequestAborted);

                timeout.CancelAfter(TimeSpan.FromSeconds(15));

                var response = await resultQueue.ReadAsync(
                    timeout.Token);

                var rezultat =
                    JsonSerializer.Deserialize<PretplatnaKartaCreateResult>(
                        response.Message.ToString());

                if (rezultat == null ||
                    rezultat.RequestId != zahtev.RequestId)
                {
                    return StatusCode(500, new
                    {
                        message = "Primljen je neispravan rezultat kupovine."
                    });
                }

                if (!rezultat.Success)
                {
                    return StatusCode(rezultat.StatusCode, new
                    {
                        message = rezultat.Message
                    });
                }

                if (rezultat.Karta == null)
                {
                    return StatusCode(500, new
                    {
                        message = "Podaci o kupljenoj karti nisu dostupni."
                    });
                }

                // Potvrda tek nakon uspešnog upisa u bazu.
                return StatusCode(201, rezultat.Karta);
            }
            catch (OperationCanceledException)
                when (!HttpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogWarning(
                    "Isteklo vreme čekanja za zahtev {RequestId}",
                    zahtev.RequestId);

                return StatusCode(504, new
                {
                    message = "Potvrda kupovine nije stigla na vreme. " +
                              "Proverite stranicu Moje karte pre ponovne kupovine."
                });
            }
            catch (OperationCanceledException)
                when (HttpContext.RequestAborted.IsCancellationRequested)
            {
                throw;
            }
            catch (RedisException ex)
            {
                _logger.LogError(
                    ex,
                    "Redis greška za zahtev {RequestId}",
                    zahtev.RequestId);

                return StatusCode(503, new
                {
                    message = "Redis komunikacija trenutno nije dostupna. " +
                              "Proverite Moje karte pre ponovne kupovine."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Greška prilikom kupovine. RequestId: {RequestId}",
                    zahtev.RequestId);

                return StatusCode(500, new
                {
                    message = "Došlo je do greške prilikom kupovine."
                });
            }
            finally
            {
                // Uklanjamo privremenu pretplatu na kanal.
                if (resultQueue != null)
                {
                    try
                    {
                        await resultQueue.UnsubscribeAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(
                            ex,
                            "Greška prilikom odjave sa Redis kanala.");
                    }
                }
            }
        }

        // GET: api/PretplatnaKarta/email/{email}
        [HttpGet("email/{email}")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            email = email.Trim().ToLowerInvariant();

            var karte = await _context.PretplatneKarte
                .AsNoTracking()
                .Include(x => x.Cenovnik)
                    .ThenInclude(x => x.Valuta)
                .Include(x => x.Cenovnik)
                    .ThenInclude(x => x.Linija)
                        .ThenInclude(x => x.VrstaLinije)
                .Include(x => x.Cenovnik)
                    .ThenInclude(x => x.TipPretplate)
                .Include(x => x.Cenovnik)
                    .ThenInclude(x => x.KategorijaPutnika)
                .Where(x => x.UserEmail.ToLower() == email)
                .OrderByDescending(x => x.DatumKupovine)
                .ToListAsync();

            var rezultat = karte
                .Select(x => PretplatnaKartaService.MapirajKartu(
                    x, x.Cenovnik))
                .ToList();

            return Ok(rezultat);
        }
    }
}