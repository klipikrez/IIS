using IIS_Backend.DTOs;
using IIS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IIS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TipPretplateController : ControllerBase
    {
        private readonly Context _context;

        public TipPretplateController(Context context)
        {
            _context = context;
        }

        // GET: api/TipPretplate
        // GET: api/TipPretplate?status=Aktivan
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status)
        {
            try
            {
                var query = _context.TipoviPretplate
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(status))
                {
                    query = query.Where(t => t.Status == status);
                }

                var tipovi = await query
                    .OrderBy(t => t.Naziv)
                    .Select(t => new TipPretplateDTO
                    {
                        Id = t.Id,
                        Naziv = t.Naziv,
                        TrajanjeDana = t.TrajanjeDana,
                        Status = t.Status
                    })
                    .ToListAsync();

                return Ok(tipovi);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/TipPretplate/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var tip = await _context.TipoviPretplate
                    .AsNoTracking()
                    .Where(t => t.Id == id)
                    .Select(t => new TipPretplateDTO
                    {
                        Id = t.Id,
                        Naziv = t.Naziv,
                        TrajanjeDana = t.TrajanjeDana,
                        Status = t.Status
                    })
                    .FirstOrDefaultAsync();

                if (tip == null)
                {
                    return NotFound("Tip pretplate nije pronađen.");
                }

                return Ok(tip);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST: api/TipPretplate
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TipPretplateDTO dto)
        {
            try
            {
                if (!ValidnoTrajanje(dto.TrajanjeDana))
                {
                    return BadRequest("Trajanje pretplate mora biti 7, 14 ili 30 dana.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                bool postojiNaziv = await _context.TipoviPretplate
                    .AnyAsync(t => t.Naziv == dto.Naziv);

                if (postojiNaziv)
                {
                    return Conflict("Tip pretplate sa tim nazivom već postoji.");
                }

                var tip = new TipPretplate
                {
                    Naziv = dto.Naziv,
                    TrajanjeDana = dto.TrajanjeDana,
                    Status = dto.Status
                };

                _context.TipoviPretplate.Add(tip);
                await _context.SaveChangesAsync();

                dto.Id = tip.Id;

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = tip.Id },
                    dto
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/TipPretplate/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TipPretplateDTO dto)
        {
            try
            {
                var tip = await _context.TipoviPretplate
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (tip == null)
                {
                    return NotFound("Tip pretplate nije pronađen.");
                }

                if (!ValidnoTrajanje(dto.TrajanjeDana))
                {
                    return BadRequest("Trajanje pretplate mora biti 7, 14 ili 30 dana.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                bool postojiNaziv = await _context.TipoviPretplate
                    .AnyAsync(t => t.Naziv == dto.Naziv && t.Id != id);

                if (postojiNaziv)
                {
                    return Conflict("Drugi tip pretplate već ima taj naziv.");
                }

                tip.Naziv = dto.Naziv;
                tip.TrajanjeDana = dto.TrajanjeDana;
                tip.Status = dto.Status;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PATCH: api/TipPretplate/5/status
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

                var tip = await _context.TipoviPretplate
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (tip == null)
                {
                    return NotFound("Tip pretplate nije pronađen.");
                }

                tip.Status = dto.Status;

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

        private static bool ValidnoTrajanje(int trajanje)
        {
            return trajanje == 7
                || trajanje == 14
                || trajanje == 30;
        }
    }
}
