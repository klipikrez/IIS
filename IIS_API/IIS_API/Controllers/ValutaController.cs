using IIS_API.DTOs.Valuta;
using IIS_API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace IIS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValutaController : ControllerBase
    {
        public IValutaService ValutaService { get; }

        public ValutaController(IValutaService konferencijaService)
        {
            ValutaService = konferencijaService;
        }

        // GET: api/<ValutaController>
        [HttpGet]
        public async Task<List<ValutaDto>> Get()
        {
            var drzave = await ValutaService.GetAll();

            return drzave.Select(x => x.ToDto()).ToList();
        }
    }
}
