using IIS_A2_Backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IIS_A2_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class IzvestajController : ControllerBase
    {
        private readonly Context _context;

        public IzvestajController(Context context)
        {
            _context = context;
        }

        // GET: api/Izvestaj/pretplatne-karte-po-danima
        [HttpGet("pretplatne-karte-po-danima")]
        public async Task<IActionResult> GetPretplatneKartePoDanima(
            [FromQuery] DateTime? datumOd,
            [FromQuery] DateTime? datumDo)
        {
            if (datumOd.HasValue && datumDo.HasValue &&
                datumOd.Value.Date > datumDo.Value.Date)
            {
                return BadRequest(new { message = "Početni datum ne može biti posle krajnjeg datuma." });
            }

            var query = _context.ProdatePretplatneKarte.AsNoTracking().AsQueryable();

            if (datumOd.HasValue)
                query = query.Where(x => x.DatumKupovine.Date >= datumOd.Value.Date);

            if (datumDo.HasValue)
                query = query.Where(x => x.DatumKupovine.Date <= datumDo.Value.Date);

            var rezultat = await query
                .GroupBy(x => x.DatumKupovine.Date)
                .Select(g => new ProdajaPretplatnihKarataPoDanimaDTO
                {
                    Datum = g.Key,
                    BrojProdatihKarata = g.Count()
                })
                .OrderBy(x => x.Datum)
                .ToListAsync();

            return Ok(rezultat);
        }

        // GET: api/Izvestaj/rezervacije-po-danima
        [HttpGet("rezervacije-po-danima")]
        public async Task<IActionResult> GetRezervacijePoDanima(
            [FromQuery] DateTime? datumOd,
            [FromQuery] DateTime? datumDo)
        {
            if (datumOd.HasValue && datumDo.HasValue &&
                datumOd.Value.Date > datumDo.Value.Date)
            {
                return BadRequest(new { message = "Početni datum ne može biti posle krajnjeg datuma." });
            }

            var query = _context.KreiraneRezervacije
                .AsNoTracking()
                .AsQueryable();

            if (datumOd.HasValue)
                query = query.Where(x => x.DatumKreiranja.Date >= datumOd.Value.Date);

            if (datumDo.HasValue)
                query = query.Where(x => x.DatumKreiranja.Date <= datumDo.Value.Date);

            var rezultat = await query
                .GroupBy(x => x.DatumKreiranja.Date)
                .Select(g => new RezervacijePoDanimaDTO
                {
                    Datum = g.Key,
                    BrojRezervacija = g.Count()
                })
                .OrderBy(x => x.Datum)
                .ToListAsync();

            return Ok(rezultat);
        }
    }
}
