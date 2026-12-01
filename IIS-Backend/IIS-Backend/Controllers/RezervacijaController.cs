using IIS_Backend;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using ZeleznicaAPI.DTOs;
using ZeleznicaAPI.Models;

namespace ZeleznicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RezervacijaController : ControllerBase
{
    private readonly Context _context;
    private static readonly TimeSpan RokRezervacije = TimeSpan.FromMinutes(15);

    public RezervacijaController(Context context) => _context = context;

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
                .Include(p => p.Vozilo)
                .FirstOrDefaultAsync(p => p.Id == dto.PolazakId);

            if (polazak is null) return NotFound("Polazak nije pronađen.");
            if (polazak.Status != "Aktivan" || polazak.Linija.Status != "Aktivan" ||
                polazak.Linija.VrstaLinije.Naziv != "Regionalna" ||
                polazak.Linija.VrstaLinije.Status != "Aktivan")
                return BadRequest("Moguće je rezervisati samo aktivan polazak aktivne regionalne linije.");
            if (polazak.VremePolaska <= DateTime.Now)
                return BadRequest("Polazak je već krenuo.");
            if (polazak.VoziloId is null || polazak.Vozilo is null)
                return BadRequest("Za ovaj polazak nije dodeljeno vozilo sa evidencijom sedišta.");
            if (ids.Count == 0) return BadRequest("Izaberite najmanje jedno mesto.");

            var seats = await _context.Mesta
                .Where(m => ids.Contains(m.Id) && m.VoziloId == polazak.VoziloId)
                .ToListAsync();
            if (seats.Count != ids.Count)
                return BadRequest("Jedno ili više izabranih mesta ne pripada vozilu na ovom polasku.");
            if (seats.Any(s => s.Zauzeto || s.Kapacitet < 1))
                return Conflict("Jedno ili više izabranih mesta nije raspoloživo.");

            var now = DateTime.Now;
            var unavailableIds = await _context.RezervisanaMesta
                .Where(r => r.Mesto.VoziloId == polazak.VoziloId &&
                            r.Rezervacija.PolazakId == dto.PolazakId &&
                            (r.Rezervacija.Status == "U obradi" || r.Rezervacija.Status == "Aktivna") &&
                            r.Rezervacija.RokVazenja > now)
                .Select(r => r.MestoId).ToListAsync();

            if (ids.Intersect(unavailableIds).Any())
                return Conflict("Jedno ili više izabranih mesta je već privremeno rezervisano.");

            await using var tx = await _context.Database.BeginTransactionAsync();
            var reservation = new Rezervacija
            {
                KodRezervacije = Convert.ToHexString(RandomNumberGenerator.GetBytes(12)),
                DatumKreiranja = now,
                RokVazenja = now.Add(RokRezervacije),
                Status = "U obradi",
                ImePutnika = dto.ImePutnika.Trim(),
                PrezimePutnika = dto.PrezimePutnika.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant(),
                BrojPutnika = ids.Count,
                PolazakId = dto.PolazakId,
                RezervisanaMesta = ids.Select(id => new RezervisanaMesta { MestoId = id, Kolicina = 1 }).ToList()
            };
            _context.Rezervacije.Add(reservation);
            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return CreatedAtAction(nameof(GetById),
                new { id = reservation.Id },
                ToResponse(reservation, seats, polazak));

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    // Read: pristup preko id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var r = await _context.Rezervacije
                .Include(x => x.Polazak).ThenInclude(p => p.Linija)
                .Include(x => x.RezervisanaMesta).ThenInclude(x => x.Mesto)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (r is null) return NotFound("Rezervacija nije pronađena.");
            if (r.Status == "U obradi" && r.RokVazenja <= DateTime.Now)
            {
                r.Status = "Istekla";
                await _context.SaveChangesAsync();
            }
            return Ok(new
            {
                r.Id,
                r.KodRezervacije,
                r.DatumKreiranja,
                r.RokVazenja,
                r.Status,
                r.ImePutnika,
                r.PrezimePutnika,
                r.Email,
                r.BrojPutnika,
                r.UkupnaCena,
                r.PolazakId,
                VremePolaska = r.Polazak.VremePolaska,
                VremeDolaska = r.Polazak.VremeDolaska,
                NazivLinije = r.Polazak.Linija.Naziv,
                Mesta = r.RezervisanaMesta.Select(m => new { m.MestoId, m.Mesto.Oznaka })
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
            var r = await _context.Rezervacije.Include(x => x.RezervisanaMesta)
                .ThenInclude(x => x.Mesto)
                .Include(x => x.Polazak)
                .FirstOrDefaultAsync(x => x.Id == id);
            if (r is null) return NotFound("Rezervacija nije pronađena.");
            if (r.Status != "U obradi" || r.RokVazenja <= DateTime.Now)
                return BadRequest("Rezervacija više nije u roku za izmenu.");

            var ids = dto.MestoIds.Distinct().ToList();
            if (ids.Count == 0 || ids.Count != dto.MestoIds.Count)
                return BadRequest("Izaberite jedinstvena mesta.");

            var voziloId = r.Polazak.VoziloId;
            if (voziloId is null) return BadRequest("Polasku nije dodeljeno vozilo.");
            var seats = await _context.Mesta.Where(m => ids.Contains(m.Id) && m.VoziloId == voziloId).ToListAsync();
            if (seats.Count != ids.Count) return BadRequest("Izabrana mesta ne pripadaju vozilu polaska.");

            var otherHeld = await _context.RezervisanaMesta
                .Where(m => m.RezervacijaId != r.Id && ids.Contains(m.MestoId) &&
                            m.Rezervacija.PolazakId == r.PolazakId &&
                            (m.Rezervacija.Status == "U obradi" || m.Rezervacija.Status == "Aktivna") &&
                            m.Rezervacija.RokVazenja > DateTime.Now)
                .Select(m => m.MestoId).ToListAsync();
            if (ids.Intersect(otherHeld).Any() || seats.Any(s => s.Zauzeto))
                return Conflict("Jedno ili više izabranih mesta nije raspoloživo.");

            _context.RezervisanaMesta.RemoveRange(r.RezervisanaMesta);
            r.RezervisanaMesta = ids.Select(id => new RezervisanaMesta
            { RezervacijaId = r.Id, MestoId = id, Kolicina = 1 }).ToList();
            r.BrojPutnika = ids.Count;
            r.ImePutnika = dto.ImePutnika.Trim();
            r.PrezimePutnika = dto.PrezimePutnika.Trim();
            r.Email = dto.Email.Trim().ToLowerInvariant();
            await _context.SaveChangesAsync();
            return NoContent();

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

    private static object ToResponse(Rezervacija r, List<Mesto> seats, Polazak p) => new
    {
        r.Id,
        r.KodRezervacije,
        r.DatumKreiranja,
        r.RokVazenja,
        r.Status,
        r.ImePutnika,
        r.PrezimePutnika,
        r.Email,
        r.BrojPutnika,
        r.PolazakId,
        VremePolaska = p.VremePolaska,
        VremeDolaska = p.VremeDolaska,
        Mesta = seats.Select(s => new { s.Id, s.Oznaka })
    };
}
