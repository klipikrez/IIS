using IIS_Backend.DTOs;
using IIS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IIS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ValutaController : ControllerBase
    {
        private readonly Context _context;

        public ValutaController(Context context)
        {
            _context = context;
        }

        // GET: api/Valuta
        // GET: api/Valuta?status=Aktivan
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status)
        {
            try
            {
                var query = _context.Valute
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(status))
                {
                    query = query.Where(v => v.Status == status);
                }

                var valute = await query
                    .OrderBy(v => v.Naziv)
                    .Select(v => new ValutaDTO
                    {
                        Id = v.Id,
                        Naziv = v.Naziv,
                        Oznaka = v.Oznaka,
                        Status = v.Status
                    })
                    .ToListAsync();

                return Ok(valute);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/Valuta/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var valuta = await _context.Valute
                    .AsNoTracking()
                    .Where(v => v.Id == id)
                    .Select(v => new ValutaDTO
                    {
                        Id = v.Id,
                        Naziv = v.Naziv,
                        Oznaka = v.Oznaka,
                        Status = v.Status
                    })
                    .FirstOrDefaultAsync();

                if (valuta == null)
                {
                    return NotFound("Valuta nije pronađena.");
                }

                return Ok(valuta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST: api/Valuta
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ValutaDTO dto)
        {
            try
            {
                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                bool postojiNaziv = await _context.Valute
                    .AnyAsync(v => v.Naziv == dto.Naziv);

                if (postojiNaziv)
                {
                    return Conflict("Valuta sa tim nazivom već postoji.");
                }

                bool postojiOznaka = await _context.Valute
                    .AnyAsync(v => v.Oznaka == dto.Oznaka);

                if (postojiOznaka)
                {
                    return Conflict("Valuta sa tom oznakom već postoji.");
                }

                var valuta = new Valuta
                {
                    Naziv = dto.Naziv,
                    Oznaka = dto.Oznaka.ToUpperInvariant(),
                    Status = dto.Status
                };

                _context.Valute.Add(valuta);
                await _context.SaveChangesAsync();

                dto.Id = valuta.Id;
                dto.Oznaka = valuta.Oznaka;

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = valuta.Id },
                    dto
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/Valuta/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ValutaDTO dto)
        {
            try
            {
                var valuta = await _context.Valute
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (valuta == null)
                {
                    return NotFound("Valuta nije pronađena.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                bool postojiNaziv = await _context.Valute
                    .AnyAsync(v => v.Naziv == dto.Naziv && v.Id != id);

                if (postojiNaziv)
                {
                    return Conflict("Druga valuta već ima taj naziv.");
                }

                string oznaka = dto.Oznaka.ToUpperInvariant();

                bool postojiOznaka = await _context.Valute
                    .AnyAsync(v => v.Oznaka == oznaka && v.Id != id);

                if (postojiOznaka)
                {
                    return Conflict("Druga valuta već koristi tu oznaku.");
                }

                valuta.Naziv = dto.Naziv;
                valuta.Oznaka = oznaka;
                valuta.Status = dto.Status;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PATCH: api/Valuta/5/status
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

                var valuta = await _context.Valute
                    .FirstOrDefaultAsync(v => v.Id == id);

                if (valuta == null)
                {
                    return NotFound("Valuta nije pronađena.");
                }

                valuta.Status = dto.Status;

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
