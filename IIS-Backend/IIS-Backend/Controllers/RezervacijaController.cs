using IIS_Backend;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Text.Json;
using ZeleznicaAPI.DTOs;
using ZeleznicaAPI.Models;

namespace ZeleznicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RezervacijaController : ControllerBase
{
    public const string RezervacijaCreateQueueName = "rezervacija_create_queue";
    public ISubscriber Subscriber { get; }
    private readonly Context _context;
    //private static readonly TimeSpan RokRezervacije = TimeSpan.FromMinutes(15);

    public RezervacijaController(IConnectionMultiplexer redisConnectionMultiplexer, Context context)
    {
        Subscriber = redisConnectionMultiplexer.GetSubscriber();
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

    // Create: privremeno drži odabrana mesta 15 minuta.
    [HttpPost]
    public async Task<IActionResult> Create(KreirajRezervacijuDTO dto)
    {
        try
        {
            var ids = dto.MestoIds.Distinct().ToList();
            if (ids.Count != dto.MestoIds.Count)
                return BadRequest("Ista mesta ne mogu biti izabrana više puta.");

            var polazak = await _context.Polasci
                .Include(p => p.Linija).ThenInclude(l => l.VrstaLinije)
                .FirstOrDefaultAsync(p => p.Id == dto.PolazakId);

            if (polazak is null) return NotFound("Polazak nije pronađen.");
            if (polazak.Status != "Aktivan" || polazak.Linija.Status != "Aktivan" ||
                polazak.Linija.VrstaLinije.Naziv == "Međunarodna" ||
                polazak.Linija.VrstaLinije.Status != "Aktivan")
                return BadRequest("Moguće je rezervisati samo aktivan polazak aktivne regionalne linije.");
            if (polazak.VremePolaska <= DateTime.Now)
                return BadRequest("Polazak je već krenuo.");

            if (ids.Count == 0) return BadRequest("Izaberite najmanje jedno mesto.");

            var datumPutovanja = polazak.VremePolaska.Date;
            var cenovnik = await _context.Cenovnici
                .Include(c => c.Valuta)
                .FirstOrDefaultAsync(c => c.Id == dto.CenovnikId &&
                    c.LinijaId == polazak.LinijaId &&
                    c.Status == "Aktivan" &&
                    c.TipPretplateId == null &&
                    c.DatumVazenjaOd <= datumPutovanja &&
                    (c.DatumVazenjaDo == null || c.DatumVazenjaDo >= datumPutovanja) &&
                    c.KategorijaPutnika.Status == "Aktivan" &&
                    c.Valuta.Status == "Aktivan");
            if (cenovnik is null)
                return BadRequest("Izabrana cena više nije važeća za ovaj polazak.");

            Promocija? promocija = null;
            if (dto.PromocijaId.HasValue)
            {
                promocija = await _context.Promocije
                    .FirstOrDefaultAsync(p => p.Id == dto.PromocijaId.Value &&
                        p.Status == "Aktivan" &&
                        p.DatumOd < datumPutovanja.AddDays(1) &&
                        p.DatumDo >= datumPutovanja &&
                        p.Linije.Any(l => l.LinijaId == polazak.LinijaId));
                if (promocija is null)
                    return BadRequest("Izabrani popust više nije dostupan za ovaj polazak.");
            }

            var procenatPopusta = promocija?.ProcenatPopusta ?? 0;
            dto.UkupnaCena = decimal.Round(
                cenovnik.Cena * ids.Count * (100 - procenatPopusta) / 100,
                2,
                MidpointRounding.AwayFromZero);
            dto.CenaPoOsobi = cenovnik.Cena;
            dto.ProcenatPopusta = procenatPopusta;
            dto.CenovnikId = cenovnik.Id;
            dto.ValutaOznaka = cenovnik.Valuta.Oznaka.Trim();
            dto.NazivPromocije = promocija?.Naziv;

            var now = DateTime.Now;
            //var unavailableIds = polazak.zauzetaMesta.Select(id => int.Parse(id)).ToList();

            //if (ids.Intersect(unavailableIds).Any())
            //    return Conflict("Jedno ili više izabranih mesta je već privremeno rezervisano.");


            var receivers = await Subscriber.PublishAsync(RedisChannel.Literal(RezervacijaCreateQueueName), JsonSerializer.Serialize(dto));


            if (receivers > 0)
            {
                Console.WriteLine("??????????Zahtev za prijavu (" + dto.Email + ") poslat na " + RezervacijaCreateQueueName + ", primilo ga je " + receivers + " pretplatnika");
            }
            else
            {
                Console.WriteLine("!!!!!!!!!!!!!Zahtev za prijavu (" + dto.Email + ") poslat na " + RezervacijaCreateQueueName + ", ali niko nije pretplacen - zahtev je izgubljen");
                return StatusCode(503, "Rezervacija trenutno nije dostupna. Pokušajte ponovo.");
            }



            return Ok(new
            {
                dto.UkupnaCena,
                dto.ValutaOznaka,
                dto.NazivPromocije,
                ProcenatPopusta = procenatPopusta
            });

        }
        catch (Exception e)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru. " + e.Message);
        }
    }

    // Read: pristup preko id
    [HttpGet("{email}")]
    public async Task<IActionResult> GetByEmail(string email)
    {
        try
        {
            var r = await _context.Rezervacije
                .Include(x => x.Polazak).ThenInclude(p => p.Linija)
                .Include(x => x.Promocija)
                .FirstOrDefaultAsync(x => x.Email == email);
            if (r is null) return NotFound("Rezervacija nije pronađena.");
            /*if (r.Status == "U obradi" && r.RokVazenja <= DateTime.Now)
            {
                r.Status = "Istekla";
                await _context.SaveChangesAsync();
            }*/
            return Ok(new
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
                r.UkupnaCena,
                ValutaOznaka = _context.Cenovnici
                    .Where(c => c.Id == r.CenovnikId)
                    .Select(c => c.Valuta.Oznaka)
                    .FirstOrDefault(),
                NazivPromocije = r.Promocija == null ? null : r.Promocija.Naziv,
                r.PolazakId,
                VremePolaska = r.Polazak.VremePolaska,
                VremeDolaska = r.Polazak.VremeDolaska,
                NazivLinije = r.Polazak.Linija.Naziv,
                Mesta = r.RezervisanaMesta
            });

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
