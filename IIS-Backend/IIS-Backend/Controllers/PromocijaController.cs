using IIS_Backend;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZeleznicaAPI.DTOs;
using ZeleznicaAPI.Models;

namespace ZeleznicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PromocijaController : ControllerBase
{
    private readonly Context _context;
    public PromocijaController(Context context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status)
    {
        try
        {
            var q = _context.Promocije.AsNoTracking().Include(x => x.Linije).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status == status);
            var data = await q.OrderBy(x => x.Id).ToListAsync();
            return Ok(data.Select(ToDto));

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
            var x = await _context.Promocije.AsNoTracking().Include(p => p.Linije)
                .FirstOrDefaultAsync(p => p.Id == id);
            return x is null ? NotFound() : Ok(ToDto(x));

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(PromocijaDTO dto)
    {
        try
        {
            var error = await Validate(dto);
            if (error != null) return BadRequest(error);
            var x = new Promocija
            {
                Naziv = dto.Naziv.Trim(),
                Opis = dto.Opis,
                ProcenatPopusta = dto.ProcenatPopusta,
                DatumOd = dto.DatumOd,
                DatumDo = dto.DatumDo,
                Status = dto.Status,
                Linije = dto.LinijaIds.Distinct().Select(id => new PromocijaVaziZaLiniju { LinijaId = id }).ToList()
            };
            _context.Promocije.Add(x);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = x.Id }, ToDto(x));

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PromocijaDTO dto)
    {
        try
        {
            var x = await _context.Promocije.Include(p => p.Linije)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (x is null) return NotFound();
            var error = await Validate(dto);
            if (error != null) return BadRequest(error);
            x.Naziv = dto.Naziv.Trim(); x.Opis = dto.Opis;
            x.ProcenatPopusta = dto.ProcenatPopusta; x.DatumOd = dto.DatumOd;
            x.DatumDo = dto.DatumDo; x.Status = dto.Status;
            _context.PromocijeVaziZaLinije.RemoveRange(x.Linije);
            x.Linije = dto.LinijaIds.Distinct().Select(id =>
                new PromocijaVaziZaLiniju { LinijaId = id, PromocijaId = x.Id }).ToList();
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
            var x = await _context.Promocije.FindAsync(id);
            if (x is null) return NotFound();
            if (!ValidStatus(status)) return BadRequest("Neispravan status.");
            x.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    private async Task<string?> Validate(PromocijaDTO dto)
    {
        if (!ValidStatus(dto.Status)) return "Neispravan status.";
        if (dto.ProcenatPopusta <= 0 || dto.ProcenatPopusta > 100)
            return "Popust mora biti veći od 0 i najviše 100.";
        if (dto.DatumDo.Date < dto.DatumOd.Date)
            return "Datum završetka ne može biti pre datuma početka.";
        if (dto.LinijaIds.Distinct().Count() != dto.LinijaIds.Count)
            return "Lista linija sadrži duplikate.";
        var ids = dto.LinijaIds.Distinct().ToList();
        var count = await _context.Linije.CountAsync(l => ids.Contains(l.Id));
        return count == ids.Count ? null : "Jedna ili više linija ne postoje.";
    }

    private static bool ValidStatus(string? s) => s is "U obradi" or "Aktivan" or "Pasivan";
    private static PromocijaDTO ToDto(Promocija x) => new()
    {
        Id = x.Id,
        Naziv = x.Naziv,
        Opis = x.Opis,
        ProcenatPopusta = x.ProcenatPopusta,
        DatumOd = x.DatumOd,
        DatumDo = x.DatumDo,
        Status = x.Status,
        LinijaIds = x.Linije.Select(l => l.LinijaId).ToList()
    };
}
