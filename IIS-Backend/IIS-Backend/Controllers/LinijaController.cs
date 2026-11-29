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
    public async Task<IActionResult> GetAll()
    {
        var items = await _context.Linije.AsNoTracking()
            .Include(x => x.Stajalista)
            .OrderBy(x => x.Id).ToListAsync();
        return Ok(items.Select(ToDto));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var item = await _context.Linije.AsNoTracking()
            .Include(x => x.Stajalista)
            .FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<IActionResult> Create(LinijaDTO dto)
    {
        var error = await Validate(dto);
        if (error is not null) return BadRequest(error);

        var item = new Linija
        {
            Naziv = dto.Naziv,
            Opis = dto.Opis,
            RokIzmene = dto.RokIzmene,
            PolaznaStanicaId = dto.PolaznaStanicaId,
            DolaznaStanicaId = dto.DolaznaStanicaId,
            VrstaLinijeId = dto.VrstaLinijeId,
            Status = dto.Status,
            Stajalista = dto.Stajalista.Select(s => new Stajaliste
            {
                StanicaId = s.StanicaId,
                Redosled = s.Redosled
            }).ToList()
        };
        _context.Linije.Add(item);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, ToDto(item));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, LinijaDTO dto)
    {
        var item = await _context.Linije.Include(x => x.Stajalista)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (item is null) return NotFound();

        var error = await Validate(dto);
        if (error is not null) return BadRequest(error);

        item.Naziv = dto.Naziv; item.Opis = dto.Opis; item.RokIzmene = dto.RokIzmene;
        item.PolaznaStanicaId = dto.PolaznaStanicaId;
        item.DolaznaStanicaId = dto.DolaznaStanicaId;
        item.VrstaLinijeId = dto.VrstaLinijeId; item.Status = dto.Status;

        _context.Stajalista.RemoveRange(item.Stajalista);
        item.Stajalista = dto.Stajalista.Select(s => new Stajaliste
        {
            LinijaId = id,
            StanicaId = s.StanicaId,
            Redosled = s.Redosled
        }).ToList();

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _context.Linije.FindAsync(id);
        if (item is null) return NotFound();
        _context.Linije.Remove(item);
        try { await _context.SaveChangesAsync(); }
        catch (DbUpdateException) { return Conflict("Linija ima povezane polaske i ne može biti obrisana."); }
        return NoContent();
    }

    private async Task<string?> Validate(LinijaDTO dto)
    {
        if (dto.PolaznaStanicaId == dto.DolaznaStanicaId)
            return "Polazna i dolazna stanica moraju biti različite.";

        var stops = dto.Stajalista.OrderBy(x => x.Redosled).ToList();
        if (stops.Count < 2)
            return "Lista stajališta mora sadržati najmanje polaznu i dolaznu stanicu.";
        if (stops.Select(x => x.Redosled).Distinct().Count() != stops.Count ||
            stops.Select(x => x.StanicaId).Distinct().Count() != stops.Count)
            return "Redosled i stanice moraju biti jedinstveni.";
        if (stops.First().StanicaId != dto.PolaznaStanicaId ||
            stops.Last().StanicaId != dto.DolaznaStanicaId)
            return "Lista stajališta mora početi polaznom i završiti dolaznom stanicom.";
        if (stops.Any(x => x.Redosled < 1))
            return "Redosled mora biti pozitivan.";

        var ids = stops.Select(x => x.StanicaId).Distinct().ToList();
        var count = await _context.Stanice.CountAsync(x => ids.Contains(x.Id));
        if (count != ids.Count) return "Jedna ili više stanica ne postoje.";

        if (!await _context.VrsteLinija.AnyAsync(x => x.Id == dto.VrstaLinijeId))
            return "Vrsta linije ne postoji.";

        return null;
    }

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
