using IIS_Backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VrstaLinijeController : ControllerBase
    {
        private readonly Context _context;

        public VrstaLinijeController(Context context)
        {
            _context = context;
        }

        // GET: api/VrstaLinije
        // GET: api/VrstaLinije?status=Aktivan
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status)
        {
            try
            {
                var query = _context.VrsteLinija
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(status))
                {
                    query = query.Where(v => v.Status == status);
                }

                var vrsteLinija = await query
                    .OrderBy(v => v.Naziv)
                    .Select(v => new VrstaLinijeDTO
                    {
                        Id = v.Id,
                        Naziv = v.Naziv,
                        Opis = v.Opis,
                        Status = v.Status
                    })
                    .ToListAsync();

                return Ok(vrsteLinija);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/VrstaLinije/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var vrstaLinije = await _context.VrsteLinija
                    .AsNoTracking()
                    .Where(v => v.Id == id)
                    .Select(v => new VrstaLinijeDTO
                    {
                        Id = v.Id,
                        Naziv = v.Naziv,
                        Opis = v.Opis,
                        Status = v.Status
                    })
                    .FirstOrDefaultAsync();

                if (vrstaLinije == null)
                {
                    return NotFound("Vrsta linije nije pronađena.");
                }

                return Ok(vrstaLinije);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST: api/VrstaLinije
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] VrstaLinijeDTO dto)
        {
            try
            {
                bool postojiNaziv = await _context.VrsteLinija
                    .AnyAsync(v => v.Naziv == dto.Naziv);

                if (postojiNaziv)
                {
                    return Conflict("Vrsta linije sa tim nazivom već postoji.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                var vrstaLinije = new VrstaLinije
                {
                    Naziv = dto.Naziv,
                    Opis = dto.Opis,
                    Status = dto.Status
                };

                _context.VrsteLinija.Add(vrstaLinije);
                await _context.SaveChangesAsync();

                dto.Id = vrstaLinije.Id;

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = vrstaLinije.Id },
                    dto
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/VrstaLinije/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] VrstaLinijeDTO dto)
        {
            try
            {
                var vrstaLinije = await _context.VrsteLinija
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (vrstaLinije == null)
                {
                    return NotFound("Vrsta linije nije pronađena.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                bool postojiNaziv = await _context.VrsteLinija
                    .AnyAsync(v => v.Naziv == dto.Naziv && v.Id != id);

                if (postojiNaziv)
                {
                    return Conflict("Druga vrsta linije već ima taj naziv.");
                }

                vrstaLinije.Naziv = dto.Naziv;
                vrstaLinije.Opis = dto.Opis;
                vrstaLinije.Status = dto.Status;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PATCH: api/VrstaLinije/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] PromenaStatusaDTO dto)
        {
            try
            {
                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                var vrstaLinije = await _context.VrsteLinija
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (vrstaLinije == null)
                {
                    return NotFound("Vrsta linije nije pronađena.");
                }

                vrstaLinije.Status = dto.Status;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        private static bool ValidanStatus(string status)
        {
            return status == "U obradi"
                || status == "Aktivan"
                || status == "Pasivan";
        }
    }
}
