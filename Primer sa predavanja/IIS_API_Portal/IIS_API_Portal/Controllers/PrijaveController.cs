using IIS_API_Portal.DataAccess;
using IIS_API_Portal.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IIS_API_Portal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrijaveController : ControllerBase
    {
        public Context Context { get; }

        public PrijaveController(Context context)
        {
            Context = context;
        }

        [HttpGet("po-danu")]
        public Task<List<PrijavePoDanu>> GetPrijavePoDanu()
        {
            return Context.PrijavePoDanu.ToListAsync();
        }

        [HttpGet("po-drzavi")]
        public Task<List<PrijavePoDrzavi>> GetPrijavePoDrzavi()
        {
            return Context.PrijavePoDrzavi.ToListAsync();
        }
    }
}
