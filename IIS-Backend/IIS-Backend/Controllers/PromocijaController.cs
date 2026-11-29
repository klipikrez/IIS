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
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.Promocije.AsNoTracking().Include(x => x.Linije)
            .Select(x => ToDto(x)).ToListAsync();
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await _context.Promocije.Include(p => p.Linije)
            .FirstOrDefaultAsync(p => p.Id == id);
        return x is null ? NotFound() : Ok(ToDto(x));
    }

    [HttpPost]
    public async Task<IActionResult> Create(PromocijaDTO dto)
    {
        var error = await Validate(dto);
        if (error is not null) return BadRequest(error);

        var x = new Promocija
        {
            Naziv = dto.Naziv,
            Opis = dto.Opis,
            ProcenatPopusta = dto.ProcenatPopusta,
            DatumOd = dto.DatumOd,
            DatumDo = dto.DatumDo,
            Status = dto.Status,
            Linije = dto.LinijaIds.Distinct().Select(id => new PromocijaVaziZaLiniju
            {
                LinijaId = id
            }).ToList()
        };
        _context.Promocije.Add(x);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = x.Id }, ToDto(x));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PromocijaDTO dto)
    {
        var x = await _context.Promocije.Include(p => p.Linije)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (x is null) return NotFound();

        var error = await Validate(dto);
        if (error is not null) return BadRequest(error);

        x.Naziv = dto.Naziv; x.Opis = dto.Opis; x.ProcenatPopusta = dto.ProcenatPopusta;
        x.DatumOd = dto.DatumOd; x.DatumDo = dto.DatumDo; x.Status = dto.Status;
        _context.PromocijeVaziZaLinije.RemoveRange(x.Linije);
        x.Linije = dto.LinijaIds.Distinct().Select(lid => new PromocijaVaziZaLiniju
        {
            LinijaId = lid,
            PromocijaId = id
        }).ToList();

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await _context.Promocije.FindAsync(id);
        if (x is null) return NotFound();
        _context.Promocije.Remove(x);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> Validate(PromocijaDTO dto)
    {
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
