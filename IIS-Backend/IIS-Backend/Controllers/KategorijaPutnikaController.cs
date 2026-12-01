using IIS_Backend.DTOs;
using IIS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IIS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class KategorijaPutnikaController : ControllerBase
    {
        private readonly Context _context;

        public KategorijaPutnikaController(Context context)
        {
            _context = context;
        }

        // GET: api/KategorijaPutnika
        // GET: api/KategorijaPutnika?status=Aktivan
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status)
        {
            try
            {
                var query = _context.KategorijePutnika
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(status))
                {
                    query = query.Where(k => k.Status == status);
                }

                var kategorije = await query
                    .OrderBy(k => k.Naziv)
                    .Select(k => new KategorijaPutnikaDTO
                    {
                        Id = k.Id,
                        Naziv = k.Naziv,
                        MinimalneGodine = k.MinimalneGodine,
                        MaksimalneGodine = k.MaksimalneGodine,
                        Status = k.Status
                    })
                    .ToListAsync();

                return Ok(kategorije);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/KategorijaPutnika/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var kategorija = await _context.KategorijePutnika
                    .AsNoTracking()
                    .Where(k => k.Id == id)
                    .Select(k => new KategorijaPutnikaDTO
                    {
                        Id = k.Id,
                        Naziv = k.Naziv,
                        MinimalneGodine = k.MinimalneGodine,
                        MaksimalneGodine = k.MaksimalneGodine,
                        Status = k.Status
                    })
                    .FirstOrDefaultAsync();

                if (kategorija == null)
                {
                    return NotFound("Kategorija putnika nije pronađena.");
                }

                return Ok(kategorija);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST: api/KategorijaPutnika
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KategorijaPutnikaDTO dto)
        {
            try
            {
                if (!ValidneGodine(dto.MinimalneGodine, dto.MaksimalneGodine))
                {
                    return BadRequest(
                        "Minimalne godine ne mogu biti veće od maksimalnih godina.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest(
                        "Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                bool postojiNaziv = await _context.KategorijePutnika
                    .AnyAsync(k => k.Naziv == dto.Naziv);

                if (postojiNaziv)
                {
                    return Conflict("Kategorija putnika sa tim nazivom već postoji.");
                }

                var kategorija = new KategorijaPutnika
                {
                    Naziv = dto.Naziv,
                    MinimalneGodine = dto.MinimalneGodine,
                    MaksimalneGodine = dto.MaksimalneGodine,
                    Status = dto.Status
                };

                _context.KategorijePutnika.Add(kategorija);
                await _context.SaveChangesAsync();

                dto.Id = kategorija.Id;

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = kategorija.Id },
                    dto
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/KategorijaPutnika/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] KategorijaPutnikaDTO dto)
        {
            try
            {
                var kategorija = await _context.KategorijePutnika
                    .FirstOrDefaultAsync(k => k.Id == id);

                if (kategorija == null)
                {
                    return NotFound("Kategorija putnika nije pronađena.");
                }

                if (!ValidneGodine(dto.MinimalneGodine, dto.MaksimalneGodine))
                {
                    return BadRequest(
                        "Minimalne godine ne mogu biti veće od maksimalnih godina.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest(
                        "Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                bool postojiNaziv = await _context.KategorijePutnika
                    .AnyAsync(k => k.Naziv == dto.Naziv && k.Id != id);

                if (postojiNaziv)
                {
                    return Conflict("Druga kategorija već ima taj naziv.");
                }

                kategorija.Naziv = dto.Naziv;
                kategorija.MinimalneGodine = dto.MinimalneGodine;
                kategorija.MaksimalneGodine = dto.MaksimalneGodine;
                kategorija.Status = dto.Status;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PATCH: api/KategorijaPutnika/5/status
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            [FromBody] PromenaStatusaDTO dto)
        {
            try
            {
                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest(
                        "Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                var kategorija = await _context.KategorijePutnika
                    .FirstOrDefaultAsync(k => k.Id == id);

                if (kategorija == null)
                {
                    return NotFound("Kategorija putnika nije pronađena.");
                }

                kategorija.Status = dto.Status;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        private static bool ValidneGodine(int? minimalne, int? maksimalne)
        {
            if (minimalne.HasValue && minimalne.Value < 0)
                return false;

            if (maksimalne.HasValue && maksimalne.Value < 0)
                return false;

            if (minimalne.HasValue && maksimalne.HasValue
                && minimalne.Value > maksimalne.Value)
                return false;

            return true;
        }

        private static bool ValidanStatus(string status)
        {
            return status == "U obradi"
                || status == "Aktivan"
                || status == "Pasivan";
        }
    }
}
