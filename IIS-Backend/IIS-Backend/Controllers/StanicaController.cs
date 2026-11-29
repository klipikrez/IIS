using IIS_Backend;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZeleznicaAPI.DTOs;
using ZeleznicaAPI.Models;

namespace ZeleznicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StanicaController : ControllerBase
{
    private readonly Context _context;
    public StanicaController(Context context) => _context = context;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StanicaDTO>>> GetAll()
        => Ok(await _context.Stanice.AsNoTracking().Select(s => ToDto(s)).ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StanicaDTO>> GetById(int id)
    {
        var s = await _context.Stanice.FindAsync(id);
        return s is null ? NotFound() : Ok(ToDto(s));
    }

    [HttpPost]
    public async Task<ActionResult<StanicaDTO>> Create(StanicaDTO dto)
    {
        var s = new Stanica { Naziv = dto.Naziv, Naselje = dto.Naselje, Status = dto.Status };
        _context.Stanice.Add(s);
        await _context.SaveChangesAsync();
        dto.Id = s.Id;
        return CreatedAtAction(nameof(GetById), new { id = s.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StanicaDTO dto)
    {
        var s = await _context.Stanice.FindAsync(id);
        if (s is null) return NotFound();
        s.Naziv = dto.Naziv;
        s.Naselje = dto.Naselje;
        s.Status = dto.Status;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await _context.Stanice.FindAsync(id);
        if (s is null) return NotFound();
        _context.Stanice.Remove(s);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Stanica se koristi u liniji i ne može biti obrisana."); }
        return NoContent();
    }

    private static StanicaDTO ToDto(Stanica s) => new()
    {
        Id = s.Id,
        Naziv = s.Naziv,
        Naselje = s.Naselje,
        Status = s.Status
    };
}
