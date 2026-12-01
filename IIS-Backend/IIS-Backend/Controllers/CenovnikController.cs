using IIS_Backend.DTOs;
using IIS_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IIS_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CenovnikController : ControllerBase
    {

        private readonly Context _context;

        public CenovnikController(Context context)
        {
            _context = context;
        }

        // GET: api/Cenovnik
        // GET: api/Cenovnik?status=Aktivan
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? status)
        {
            try
            {
                var query = _context.Cenovnici
                    .AsNoTracking()
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(status))
                {
                    query = query.Where(c => c.Status == status);
                }

                var cenovnici = await query
                    .OrderBy(c => c.LinijaId)
                    .Select(c => new CenovnikDTO
                    {
                        Id = c.Id,
                        LinijaId = c.LinijaId,
                        KategorijaPutnikaId = c.KategorijaPutnikaId,
                        TipPretplateId = c.TipPretplateId,
                        ValutaId = c.ValutaId,
                        Cena = c.Cena,
                        DatumVazenjaOd = c.DatumVazenjaOd,
                        DatumVazenjaDo = c.DatumVazenjaDo,
                        Status = c.Status
                    })
                    .ToListAsync();

                return Ok(cenovnici);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // GET: api/Cenovnik/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var cenovnik = await _context.Cenovnici
                    .AsNoTracking()
                    .Where(c => c.Id == id)
                    .Select(c => new CenovnikDTO
                    {
                        Id = c.Id,
                        LinijaId = c.LinijaId,
                        KategorijaPutnikaId = c.KategorijaPutnikaId,
                        TipPretplateId = c.TipPretplateId,
                        ValutaId = c.ValutaId,
                        Cena = c.Cena,
                        DatumVazenjaOd = c.DatumVazenjaOd,
                        DatumVazenjaDo = c.DatumVazenjaDo,
                        Status = c.Status
                    })
                    .FirstOrDefaultAsync();

                if (cenovnik == null)
                {
                    return NotFound("Cenovnik nije pronađen.");
                }

                return Ok(cenovnik);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // POST: api/Cenovnik
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CenovnikDTO dto)
        {
            try
            {
                if (!ValidniPodaci(dto))
                {
                    return BadRequest(
                        "Cena ne može biti negativna, a datum važenja do ne može biti pre datuma važenja od.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                var greska = await ProveriPovezaneEntitete(dto);

                if (greska != null)
                {
                    return BadRequest(greska);
                }

                var cenovnik = new Cenovnik
                {
                    LinijaId = dto.LinijaId,
                    KategorijaPutnikaId = dto.KategorijaPutnikaId,
                    TipPretplateId = dto.TipPretplateId,
                    ValutaId = dto.ValutaId,
                    Cena = dto.Cena,
                    DatumVazenjaOd = dto.DatumVazenjaOd,
                    DatumVazenjaDo = dto.DatumVazenjaDo,
                    Status = dto.Status
                };

                _context.Cenovnici.Add(cenovnik);
                await _context.SaveChangesAsync();

                dto.Id = cenovnik.Id;

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = cenovnik.Id },
                    dto
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PUT: api/Cenovnik/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CenovnikDTO dto)
        {
            try
            {
                var cenovnik = await _context.Cenovnici
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (cenovnik == null)
                {
                    return NotFound("Cenovnik nije pronađen.");
                }

                if (!ValidniPodaci(dto))
                {
                    return BadRequest(
                        "Cena ne može biti negativna, a datum važenja do ne može biti pre datuma važenja od.");
                }

                if (!ValidanStatus(dto.Status))
                {
                    return BadRequest("Status mora biti: U obradi, Aktivan ili Pasivan.");
                }

                var greska = await ProveriPovezaneEntitete(dto);

                if (greska != null)
                {
                    return BadRequest(greska);
                }

                cenovnik.LinijaId = dto.LinijaId;
                cenovnik.KategorijaPutnikaId = dto.KategorijaPutnikaId;
                cenovnik.TipPretplateId = dto.TipPretplateId;
                cenovnik.ValutaId = dto.ValutaId;
                cenovnik.Cena = dto.Cena;
                cenovnik.DatumVazenjaOd = dto.DatumVazenjaOd;
                cenovnik.DatumVazenjaDo = dto.DatumVazenjaDo;
                cenovnik.Status = dto.Status;

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // PATCH: api/Cenovnik/5/status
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

                var cenovnik = await _context.Cenovnici
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (cenovnik == null)
                {
                    return NotFound("Cenovnik nije pronađen.");
                }

                cenovnik.Status = dto.Status;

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

        private static bool ValidniPodaci(CenovnikDTO dto)
        {
            return dto.Cena >= 0
                && (!dto.DatumVazenjaDo.HasValue
                    || dto.DatumVazenjaDo.Value.Date >= dto.DatumVazenjaOd.Date);
        }

        private async Task<string?> ProveriPovezaneEntitete(CenovnikDTO dto)
        {
            bool postojiLinija = await _context.Linije
                .AnyAsync(l => l.Id == dto.LinijaId);

            if (!postojiLinija)
            {
                return "Linija sa prosleđenim ID-em ne postoji.";
            }

            bool postojiKategorija = await _context.KategorijePutnika
                .AnyAsync(k => k.Id == dto.KategorijaPutnikaId);

            if (!postojiKategorija)
            {
                return "Kategorija putnika sa prosleđenim ID-em ne postoji.";
            }

            if (dto.TipPretplateId.HasValue)
            {
                bool postojiTipPretplate = await _context.TipoviPretplate
                    .AnyAsync(t => t.Id == dto.TipPretplateId.Value);

                if (!postojiTipPretplate)
                {
                    return "Tip pretplate sa prosleđenim ID-em ne postoji.";
                }
            }

            bool postojiValuta = await _context.Valute
                .AnyAsync(v => v.Id == dto.ValutaId);

            if (!postojiValuta)
            {
                return "Valuta sa prosleđenim ID-em ne postoji.";
            }

            return null;
        }
    }
}
