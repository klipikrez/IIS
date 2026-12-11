using IIS_Backend;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZeleznicaAPI.DTOs;
using ZeleznicaAPI.Models;

namespace ZeleznicaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LinijaController : ControllerBase
{
    private readonly Context _context;
    public LinijaController(Context context) => _context = context;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status)
    {
        try
        {
            var q = _context.Linije.AsNoTracking().Include(x => x.Stajalista)
                .ThenInclude(x => x.Stanica).AsQueryable();
            if (!string.IsNullOrWhiteSpace(status)) q = q.Where(x => x.Status == status);
            var rows = await q.OrderBy(x => x.Id).ToListAsync();
            return Ok(rows.Select(ToDto));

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
            var x = await _context.Linije.AsNoTracking().Include(x => x.Stajalista)
                .FirstOrDefaultAsync(x => x.Id == id);
            return x is null ? NotFound() : Ok(ToDto(x));

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(LinijaDTO dto)
    {
        try
        {
            var error = await Validate(dto);
            if (error != null) return BadRequest(error);
            var x = new Linija
            {
                Naziv = dto.Naziv.Trim(),
                Opis = dto.Opis,
                RokIzmene = dto.RokIzmene,
                PolaznaStanicaId = dto.PolaznaStanicaId,
                DolaznaStanicaId = dto.DolaznaStanicaId,
                VrstaLinijeId = dto.VrstaLinijeId,
                Status = dto.Status,
                Stajalista = dto.Stajalista.OrderBy(s => s.Redosled).Select(s =>
                    new Stajaliste { StanicaId = s.StanicaId, Redosled = s.Redosled }).ToList()
            };
            _context.Linije.Add(x);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = x.Id }, ToDto(x));

        }
        catch (Exception)
        {
            return StatusCode(500, "Došlo je do interne greške na serveru.");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, LinijaDTO dto)
    {
        try
        {
            var x = await _context.Linije.Include(l => l.Stajalista).FirstOrDefaultAsync(l => l.Id == id);
            if (x is null) return NotFound();
            var error = await Validate(dto);
            if (error != null) return BadRequest(error);

            x.Naziv = dto.Naziv.Trim(); x.Opis = dto.Opis; x.RokIzmene = dto.RokIzmene;
            x.PolaznaStanicaId = dto.PolaznaStanicaId; x.DolaznaStanicaId = dto.DolaznaStanicaId;
            x.VrstaLinijeId = dto.VrstaLinijeId; x.Status = dto.Status;

            _context.Stajalista.RemoveRange(x.Stajalista);
            x.Stajalista = dto.Stajalista.OrderBy(s => s.Redosled).Select(s =>
                new Stajaliste { LinijaId = id, StanicaId = s.StanicaId, Redosled = s.Redosled }).ToList();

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
            var x = await _context.Linije.FindAsync(id);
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

    private async Task<string?> Validate(LinijaDTO dto)
    {
        //if (!ValidStatus(dto.Status)) return "Neispravan status.";
        if (dto.PolaznaStanicaId == dto.DolaznaStanicaId)
            return "Polazna i dolazna stanica moraju biti različite.";
        if (dto.RokIzmene < 0) return "Rok izmene ne može biti negativan.";
        var stops = dto.Stajalista.OrderBy(s => s.Redosled).ToList();
        if (stops.Count < 2) return "Linija mora imati najmanje polazno i dolazno stajalište.";
        if (stops.Select(s => s.Redosled).Distinct().Count() != stops.Count ||
            stops.Select(s => s.StanicaId).Distinct().Count() != stops.Count)
            return "Redosled i stanice moraju biti jedinstveni.";
        if (stops.First().StanicaId != dto.PolaznaStanicaId ||
            stops.Last().StanicaId != dto.DolaznaStanicaId)
            return "Prvo stajalište mora biti polazna, a poslednje dolazna stanica.";
        var ids = stops.Select(s => s.StanicaId).ToList();
        if (await _context.Stanice.CountAsync(s => ids.Contains(s.Id) && s.Status == "Aktivan") != ids.Count)
            return "Sve stanice na liniji moraju postojati i biti aktivne.";
        if (!await _context.VrsteLinija.AnyAsync(v => v.Id == dto.VrstaLinijeId))
            return "Vrsta linije ne postoji.";
        return null;
    }

    private static bool ValidStatus(string? s) => s is "U obradi" or "Aktivan" or "Pasivan";
    private static LinijaDTO ToDto(Linija x) => new()
    {
        Id = x.Id,
        Naziv = x.Naziv,
        Opis = x.Opis,
        RokIzmene = x.RokIzmene,
        PolaznaStanicaId = x.PolaznaStanicaId,
        DolaznaStanicaId = x.DolaznaStanicaId,
        VrstaLinijeId = x.VrstaLinijeId,
        Status = x.Status,
        Stajalista = x.Stajalista.OrderBy(s => s.Redosled)
            .Select(s => new StajalisteDTO { StanicaId = s.StanicaId, Redosled = s.Redosled }).ToList()
    };
}
