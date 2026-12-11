using IIS_Backend;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZeleznicaAPI.DTOs;
using ZeleznicaAPI.Models;

namespace ZeleznicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolazakController : ControllerBase
{
    private readonly Context _context;
    public PolazakController(Context context) => _context = context;

    // Search: samo aktivni polasci na aktivnim regionalnim linijama.
    // Naziv "Regionalna" mora odgovarati zapisu u sifarniku VrstaLinije.
    [HttpGet("search")]
    public async Task<IActionResult> Search(
    [FromQuery] int? polaznaStanicaId,
    [FromQuery] int? dolaznaStanicaId,
    [FromQuery] DateTime? datum,
    [FromQuery] DateTime? odVremena)
    {
        try
        {
            // ID kategorije odraslog putnika
            var odrasliKategorijaId = await _context.KategorijePutnika
                .Where(k => k.Naziv == "Odrasli")
                .Select(k => k.Id)
                .FirstOrDefaultAsync();

            var q = _context.Polasci.AsNoTracking()
                .Include(p => p.Linija)
                .Where(p => p.Status == "Aktivan" &&
                            p.Linija.Status == "Aktivan" &&
                            p.Linija.VrstaLinije.Naziv != "Međunarodna" &&
                            p.Linija.VrstaLinije.Status == "Aktivan");

            if (polaznaStanicaId.HasValue)
                q = q.Where(p => p.Linija.PolaznaStanicaId == polaznaStanicaId.Value);

            if (dolaznaStanicaId.HasValue)
                q = q.Where(p => p.Linija.DolaznaStanicaId == dolaznaStanicaId.Value);

            if (datum.HasValue)
            {
                var start = datum.Value.Date;
                var end = start.AddDays(1);

                q = q.Where(p => p.VremePolaska >= start &&
                                 p.VremePolaska < end);
            }

            if (odVremena.HasValue)
                q = q.Where(p => p.VremePolaska >= odVremena.Value);

            var data = await q
                .OrderBy(p => p.VremePolaska)
                .Select(p => new
                {
                    p.Id,
                    p.Status,
                    p.VremePolaska,
                    p.VremeDolaska,
                    p.LinijaId,
                    NazivLinije = p.Linija.Naziv,
                    p.Linija.PolaznaStanicaId,
                    p.Linija.DolaznaStanicaId,

                    Cena = _context.Cenovnici
                        .Where(c => c.LinijaId == p.LinijaId &&
                                    c.KategorijaPutnikaId == odrasliKategorijaId &&
                                    c.Status == "Aktivan")
                        .Select(c => (float?)c.Cena)
                        .FirstOrDefault() ?? p.Linija.Cena
                })
                .ToListAsync();

            return Ok(data);
        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var data = await _context.Polasci.AsNoTracking().Include(p => p.Linija)
                .OrderBy(p => p.VremePolaska)
                .Select(p => new
                {
                    p.Id,
                    p.Status,
                    p.VremePolaska,
                    p.VremeDolaska,
                    p.LinijaId,
                    NazivLinije = p.Linija.Naziv,
                    p.Linija.Cena
                }).ToListAsync();
            return Ok(data);

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var p = await _context.Polasci.AsNoTracking().Include(x => x.Linija)
                .FirstOrDefaultAsync(x => x.Id == id);
            return p is null ? NotFound() : Ok(new
            {
                p.Id,
                p.Status,
                p.VremePolaska,
                p.VremeDolaska,
                p.LinijaId,
                NazivLinije = p.Linija.Naziv,
                p.Linija.Cena
            });

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(PolazakDTO dto)
    {
        try
        {
            var error = await Validate(dto);
            if (error != null) return BadRequest(error);
            var p = new Polazak
            {
                Status = dto.Status,
                VremePolaska = dto.VremePolaska,
                VremeDolaska = dto.VremeDolaska,
                LinijaId = dto.LinijaId
            };
            _context.Polasci.Add(p);
            await _context.SaveChangesAsync();
            dto.Id = p.Id;
            return CreatedAtAction(nameof(GetById), new { id = p.Id }, dto);

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PolazakDTO dto)
    {
        try
        {
            var p = await _context.Polasci.FindAsync(id);
            if (p is null) return NotFound();
            var error = await Validate(dto);
            if (error != null) return BadRequest(error);
            p.Status = dto.Status; p.VremePolaska = dto.VremePolaska;
            p.VremeDolaska = dto.VremeDolaska; p.LinijaId = dto.LinijaId;
            await _context.SaveChangesAsync();
            return NoContent();

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] string status)
    {
        try
        {
            var p = await _context.Polasci.FindAsync(id);
            if (p is null) return NotFound();
            if (!ValidStatus(status)) return BadRequest("Neispravan status.");
            p.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    private async Task<string?> Validate(PolazakDTO dto)
    {
        if (!ValidStatus(dto.Status)) return "Neispravan status.";
        if (dto.VremeDolaska <= dto.VremePolaska)
            return "Vreme dolaska mora biti nakon vremena polaska.";
        var line = await _context.Linije.Include(l => l.VrstaLinije)
            .FirstOrDefaultAsync(l => l.Id == dto.LinijaId);
        if (line is null) return "Linija ne postoji.";
        /*if (line.VrstaLinije.Naziv != "Regionalna")
            return "Polazak u ovom delu sistema mora pripadati regionalnoj liniji.";*/
        return null;
    }

    private static bool ValidStatus(string? s) => s is "U obradi" or "Aktivan" or "Pasivan";
}
