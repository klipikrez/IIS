using IIS_API.DTOs.Drzava;
using IIS_API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IIS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrzavaController : ControllerBase
    {
        public IDrzavaService DrzavaService { get; }

        public DrzavaController(IDrzavaService konferencijaService)
        {
            DrzavaService = konferencijaService;
        }

        // GET: api/<DrzavaController>
        [HttpGet]
        public async Task<List<DrzavaDto>> Get()
        {
            var drzave = await DrzavaService.GetAll();

            return drzave.Select(x => x.ToDto()).ToList();
        }
    }
}
