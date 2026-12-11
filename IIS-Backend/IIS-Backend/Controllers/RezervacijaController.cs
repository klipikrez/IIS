using IIS_Backend;
using IIS_Backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Security.Cryptography;
using System.Text.Json;
using ZeleznicaAPI.DTOs;
using ZeleznicaAPI.Models;

namespace ZeleznicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RezervacijaController : ControllerBase
{
    public const string RezervacijaCreateQueueName = "rezervacija_create_queue";
    public const string RezervacijaStatusKeyPrefix = "rezervacija_status:";
    private readonly Context _context;
    private readonly IDatabase _redisDatabase;

    public RezervacijaController(IConnectionMultiplexer redisConnectionMultiplexer, Context context)
    {
        _redisDatabase = redisConnectionMultiplexer.GetDatabase();
        _context = context;
    }

    [HttpGet("{id:int}/cene")]
    public async Task<IActionResult> GetCena(int id)
    {
        try
        {
            var polazak = await _context.Polasci.AsNoTracking()
                .Include(p => p.Linija).ThenInclude(l => l.VrstaLinije)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (polazak is null) return NotFound("Polazak nije pronađen.");
            if (polazak.Status != "Aktivan" || polazak.Linija.Status != "Aktivan" ||
                polazak.Linija.VrstaLinije.Naziv == "Međunarodna" ||
                polazak.Linija.VrstaLinije.Status != "Aktivan")
                return BadRequest("Moguće je rezervisati samo aktivan polazak aktivne regionalne linije.");

            var datumPutovanja = polazak.VremePolaska.Date;
            var cenovnici = await _context.Cenovnici.AsNoTracking()
                .Where(c => c.LinijaId == polazak.LinijaId &&
                            c.Status == "Aktivan" &&
                            c.TipPretplateId == null &&
                            c.DatumVazenjaOd <= datumPutovanja &&
                            (c.DatumVazenjaDo == null || c.DatumVazenjaDo >= datumPutovanja) &&
                            c.KategorijaPutnika.Status == "Aktivan" &&
                            c.Valuta.Status == "Aktivan")
                .OrderBy(c => c.KategorijaPutnika.Naziv)
                .ThenBy(c => c.Valuta.Oznaka)
                .Select(c => new OpcijaCenovnikaDTO
                {
                    CenovnikId = c.Id,
                    KategorijaPutnikaId = c.KategorijaPutnikaId,
                    KategorijaPutnika = c.KategorijaPutnika.Naziv,
                    Cena = c.Cena,
                    ValutaOznaka = c.Valuta.Oznaka
                })
                .ToListAsync();

            var popusti = await _context.Promocije.AsNoTracking()
                .Where(p => p.Status == "Aktivan" &&
                            p.DatumOd < datumPutovanja.AddDays(1) &&
                            p.DatumDo >= datumPutovanja &&
                            p.Linije.Any(l => l.LinijaId == polazak.LinijaId))
                .OrderByDescending(p => p.ProcenatPopusta)
                .Select(p => new PopustRezervacijeDTO
                {
                    Id = p.Id,
                    Naziv = p.Naziv,
                    Opis = p.Opis,
                    ProcenatPopusta = p.ProcenatPopusta
                })
                .ToListAsync();

            return Ok(new RezervacijaCenaDTO { Cenovnici = cenovnici, Popusti = popusti });
        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    // Create queues the reservation; business validation and persistence happen in the worker.
    [HttpPost]
    public async Task<IActionResult> Create(KreirajRezervacijuDTO dto)
    {
        try
        {
            if (dto is null)
                return BadRequest("Podaci za rezervaciju su obavezni.");
            if (string.IsNullOrWhiteSpace(dto.ImePutnika) ||
                dto.ImePutnika.Trim().Length > 100 ||
                string.IsNullOrWhiteSpace(dto.PrezimePutnika) ||
                dto.PrezimePutnika.Trim().Length > 100)
                return BadRequest("Ime i prezime su obavezni i ne smeju biti duži od 100 karaktera.");
            if (string.IsNullOrWhiteSpace(dto.Email) || dto.Email.Trim().Length > 254)
                return BadRequest("Email je obavezan i ne sme biti duži od 254 karaktera.");
            if (dto.PolazakId <= 0 || dto.CenovnikId <= 0 ||
                (dto.PromocijaId.HasValue && dto.PromocijaId.Value <= 0))
                return BadRequest("Prosleđeni identifikatori nisu ispravni.");
            if (dto.MestoIds is null || dto.MestoIds.Count == 0)
                return BadRequest("Izaberite najmanje jedno mesto.");

            var ids = dto.MestoIds.Distinct().ToList();
            if (ids.Count != dto.MestoIds.Count)
                return BadRequest("Ista mesta ne mogu biti izabrana više puta.");
            if (ids.Any(id => id <= 0) || string.Join(", ", ids).Length > 100)
                return BadRequest("Izabrana mesta nisu ispravna.");

            // Check referenced records before enqueueing; the worker rechecks their current business state.
            if (!await _context.Polasci.AnyAsync(p => p.Id == dto.PolazakId))
                return BadRequest("Polazak nije pronađen.");
            if (!await _context.Cenovnici.AnyAsync(c => c.Id == dto.CenovnikId))
                return BadRequest("Cenovnik nije pronađen.");
            if (dto.PromocijaId.HasValue &&
                !await _context.Promocije.AnyAsync(p => p.Id == dto.PromocijaId.Value))
                return BadRequest("Promocija nije pronađena.");

            var code = Convert.ToHexString(RandomNumberGenerator.GetBytes(12));
            var queuedRequest = new RezervacijaCreateMessage
            {
                KodRezervacije = code,
                Podaci = new KreirajRezervacijuDTO
                {
                    PolazakId = dto.PolazakId,
                    ImePutnika = dto.ImePutnika,
                    PrezimePutnika = dto.PrezimePutnika,
                    Email = dto.Email,
                    MestoIds = ids,
                    CenovnikId = dto.CenovnikId,
                    PromocijaId = dto.PromocijaId
                }
            };

            var transaction = _redisDatabase.CreateTransaction();
            var statusWrite = transaction.StringSetAsync(
                RezervacijaStatusKeyPrefix + code,
                "U obradi");
            var queueWrite = transaction.ListRightPushAsync(
                RezervacijaCreateQueueName,
                JsonSerializer.Serialize(queuedRequest));

            if (!await transaction.ExecuteAsync())
                return StatusCode(503, "Rezervacija trenutno nije dostupna. Pokušajte ponovo.");

            await Task.WhenAll(statusWrite, queueWrite);

            return AcceptedAtAction(
                nameof(GetByCode),
                new { kod = code },
                new { KodRezervacije = code, Status = "U obradi" });
        }
        catch (Exception)
        {
            return StatusCode(503, "Zahtev za rezervaciju trenutno nije moguće poslati. Pokušajte ponovo.");
        }
    }

    [HttpGet("kod/{kod}")]
    public async Task<IActionResult> GetByCode(string kod)
    {
        try
        {
            var reservation = await _context.Rezervacije
                .AsNoTracking()
                .Include(x => x.Polazak).ThenInclude(p => p.Linija)
                .Include(x => x.Promocija)
                .FirstOrDefaultAsync(x => x.KodRezervacije == kod);

            if (reservation is null)
            {
                var status = await _redisDatabase.StringGetAsync(RezervacijaStatusKeyPrefix + kod);
                if (!status.HasValue)
                    return NotFound("Rezervacija nije pronađena.");

                return Ok(new { KodRezervacije = kod, Status = status.ToString() });
            }

            return Ok(new
            {
                reservation.Id,
                reservation.KodRezervacije,
                reservation.DatumKreiranja,
                reservation.Status,
                reservation.ImePutnika,
                reservation.PrezimePutnika,
                reservation.Email,
                reservation.BrojPutnika,
                reservation.UkupnaCena,
                ValutaOznaka = await _context.Cenovnici
                    .Where(c => c.Id == reservation.CenovnikId)
                    .Select(c => c.Valuta.Oznaka)
                    .FirstOrDefaultAsync(),
                NazivPromocije = reservation.Promocija == null ? null : reservation.Promocija.Naziv,
                reservation.PolazakId,
                VremePolaska = reservation.Polazak.VremePolaska,
                VremeDolaska = reservation.Polazak.VremeDolaska,
                NazivLinije = reservation.Polazak.Linija.Naziv,
                Mesta = reservation.RezervisanaMesta
            });
        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpGet("{email}")]
    public async Task<IActionResult> GetByEmail(string email)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email je obavezan.");

            var normalizedEmail = email.Trim().ToLowerInvariant();
            var reservations = await _context.Rezervacije
                .AsNoTracking()
                .Where(r => r.Email == normalizedEmail)
                .OrderByDescending(r => r.DatumKreiranja)
                .Select(r => new
                {
                    r.Id,
                    r.KodRezervacije,
                    r.DatumKreiranja,
                    r.Status,
                    r.ImePutnika,
                    r.PrezimePutnika,
                    r.Email,
                    r.BrojPutnika,
                    r.UkupnaCena,
                    AdultFare = _context.Cenovnici
                        .Where(c => c.LinijaId == r.Polazak.LinijaId &&
                                    c.KategorijaPutnikaId == 4 &&
                                    c.TipPretplateId == null &&
                                    c.Status == "Aktivan" &&
                                    c.DatumVazenjaOd <= r.Polazak.VremePolaska.Date &&
                                    (c.DatumVazenjaDo == null ||
                                     c.DatumVazenjaDo >= r.Polazak.VremePolaska.Date) &&
                                    c.KategorijaPutnika.Status == "Aktivan" &&
                                    c.Valuta.Status == "Aktivan")
                        .OrderByDescending(c => c.DatumVazenjaOd)
                        .ThenByDescending(c => c.Id)
                        .Select(c => new { c.Cena, ValutaOznaka = c.Valuta.Oznaka })
                        .FirstOrDefault(),
                    CenaLinije = r.Polazak.Linija.Cena,
                    NazivPromocije = r.Promocija == null ? null : r.Promocija.Naziv,
                    r.PolazakId,
                    VremePolaska = r.Polazak.VremePolaska,
                    VremeDolaska = r.Polazak.VremeDolaska,
                    NazivLinije = r.Polazak.Linija.Naziv,
                    Mesta = r.RezervisanaMesta
                })
                .ToListAsync();

            return Ok(reservations.Select(r => new
            {
                r.Id,
                r.KodRezervacije,
                r.DatumKreiranja,
                r.Status,
                r.ImePutnika,
                r.PrezimePutnika,
                r.Email,
                r.BrojPutnika,
                r.UkupnaCena,
                CenaZaPrikaz = r.AdultFare?.Cena ?? (decimal)r.CenaLinije,
                ValutaZaPrikaz = r.AdultFare?.ValutaOznaka ?? "RSD",
                r.NazivPromocije,
                r.PolazakId,
                r.VremePolaska,
                r.VremeDolaska,
                r.NazivLinije,
                r.Mesta
            }));
        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    // Update: dozvoljeno samo dok je privremena rezervacija važeća.
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, IzmeniRezervacijuDTO dto)
    {
        try
        {
            var r = await _context.Rezervacije
                .FirstOrDefaultAsync(x => x.Id == id);
            if (r is null) return NotFound("Rezervacija nije pronađena.");
            /*if (r.Status != "U obradi" || r.RokVazenja <= DateTime.Now)
                return BadRequest("Rezervacija više nije u roku za izmenu.");*/

            var ids = dto.MestoIds.Distinct().ToList();
            if (ids.Count == 0 || ids.Count != dto.MestoIds.Count)
                return BadRequest("Izaberite jedinstvena mesta.");

            r.BrojPutnika = ids.Count;
            if (r.CenaPoOsobi.HasValue)
            {
                r.UkupnaCena = decimal.Round(
                    r.CenaPoOsobi.Value * ids.Count * (100 - r.ProcenatPopusta) / 100,
                    2,
                    MidpointRounding.AwayFromZero);
            }
            r.RezervisanaMesta = string.Join(", ", ids);
            r.ImePutnika = dto.ImePutnika.Trim();
            r.PrezimePutnika = dto.PrezimePutnika.Trim();
            r.Email = dto.Email.Trim().ToLowerInvariant();
            await _context.SaveChangesAsync();
            return Ok(new { r.UkupnaCena });

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    // Cancel: logičko otkazivanje, zapis ostaje u bazi.
    [HttpPatch("{id}/cancel")]
    public async Task<IActionResult> Cancel(int id, [FromQuery] string email)
    {
        try
        {
            var r = await _context.Rezervacije
                .FirstOrDefaultAsync(x => x.Id == id);
            if (r is null) return NotFound("Rezervacija nije pronađena.");
            if (r.Status is "Otkazana" or "Istekla")
                return BadRequest("Rezervacija je već otkazana ili istekla.");
            r.Status = "Otkazana";
            await _context.SaveChangesAsync();
            return NoContent();

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    private static object ToResponse(Rezervacija r, List<int> seats, Polazak p) => new
    {
        r.Id,
        r.KodRezervacije,
        r.DatumKreiranja,
        //r.RokVazenja,
        r.Status,
        r.ImePutnika,
        r.PrezimePutnika,
        r.Email,
        r.BrojPutnika,
        r.PolazakId,
        VremePolaska = p.VremePolaska,
        VremeDolaska = p.VremeDolaska,
        Mesta = seats
    };
}
