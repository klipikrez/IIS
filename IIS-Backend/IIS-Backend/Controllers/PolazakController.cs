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

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var data = await _context.Polasci.AsNoTracking().Include(x => x.Linija)
            .OrderBy(x => x.VremePolaska)
            .Select(x => new
            {
                x.Id,
                x.Status,
                x.VremePolaska,
                x.VremeDolaska,
                x.LinijaId,
                NazivLinije = x.Linija.Naziv
            }).ToListAsync();
        return Ok(data);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var x = await _context.Polasci.AsNoTracking().Include(p => p.Linija)
            .FirstOrDefaultAsync(p => p.Id == id);
        return x is null ? NotFound() : Ok(new
        {
            x.Id,
            x.Status,
            x.VremePolaska,
            x.VremeDolaska,
            x.LinijaId,
            NazivLinije = x.Linija.Naziv
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(PolazakDTO dto)
    {
        if (dto.VremeDolaska <= dto.VremePolaska)
            return BadRequest("Vreme dolaska mora biti nakon vremena polaska.");
        if (!await _context.Linije.AnyAsync(x => x.Id == dto.LinijaId))
            return BadRequest("Linija ne postoji.");

        var x = new Polazak
        {
            Status = dto.Status,
            VremePolaska = dto.VremePolaska,
            VremeDolaska = dto.VremeDolaska,
            LinijaId = dto.LinijaId
        };
        _context.Polasci.Add(x);
        await _context.SaveChangesAsync();
        dto.Id = x.Id;
        return CreatedAtAction(nameof(GetById), new { id = x.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PolazakDTO dto)
    {
        var x = await _context.Polasci.FindAsync(id);
        if (x is null) return NotFound();
        if (dto.VremeDolaska <= dto.VremePolaska)
            return BadRequest("Vreme dolaska mora biti nakon vremena polaska.");
        if (!await _context.Linije.AnyAsync(l => l.Id == dto.LinijaId))
            return BadRequest("Linija ne postoji.");

        x.Status = dto.Status; x.VremePolaska = dto.VremePolaska;
        x.VremeDolaska = dto.VremeDolaska; x.LinijaId = dto.LinijaId;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await _context.Polasci.FindAsync(id);
        if (x is null) return NotFound();
        _context.Polasci.Remove(x);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
