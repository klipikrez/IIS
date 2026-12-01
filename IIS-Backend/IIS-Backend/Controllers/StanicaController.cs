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
    {
        try
        {
            return Ok(await _context.Stanice.AsNoTracking()
                .OrderBy(x => x.Naziv).Select(x => ToDto(x)).ToListAsync());
        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StanicaDTO>> GetById(int id)
    {
        try
        {
            var x = await _context.Stanice.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
            return x is null ? NotFound() : Ok(ToDto(x));

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPost]
    public async Task<ActionResult<StanicaDTO>> Create(StanicaDTO dto)
    {
        try
        {
            if (!ValidStatus(dto.Status)) return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
            var x = new Stanica { Naziv = dto.Naziv.Trim(), Naselje = dto.Naselje, Status = dto.Status };
            _context.Stanice.Add(x);
            await _context.SaveChangesAsync();
            dto.Id = x.Id;
            return CreatedAtAction(nameof(GetById), new { id = x.Id }, ToDto(x));

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StanicaDTO dto)
    {
        try
        {
            var x = await _context.Stanice.FindAsync(id);
            if (x is null) return NotFound();
            if (!ValidStatus(dto.Status)) return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
            x.Naziv = dto.Naziv.Trim();
            x.Naselje = dto.Naselje;
            x.Status = dto.Status;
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
            var x = await _context.Stanice.FindAsync(id);
            if (x is null) return NotFound();
            if (!ValidStatus(status)) return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
            x.Status = status;
            await _context.SaveChangesAsync();
            return NoContent();

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    private static bool ValidStatus(string? s) => s is "U obradi" or "Aktivan" or "Pasivan";
    private static StanicaDTO ToDto(Stanica x) => new()
    { Id = x.Id, Naziv = x.Naziv, Naselje = x.Naselje, Status = x.Status };
}
