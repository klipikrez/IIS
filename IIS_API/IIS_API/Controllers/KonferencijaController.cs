using IIS_API.Caching;
using IIS_API.DTOs.Konferencija;
using IIS_API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IIS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KonferencijaController : ControllerBase
    {
        public const string KonferencijaBasicInfoCacheKey = "konferencija_basic_info";

        public ICacheService CacheService { get; }
        public IKonferencijaService KonferencijaService { get; }

        public KonferencijaController(ICacheService cacheService, IKonferencijaService konferencijaService)
        {
            CacheService = cacheService;
            KonferencijaService = konferencijaService;
        }

        // GET: api/<KonferencijaController>
        [HttpGet]
        public async Task<KonferencijaBasicInfoDto> Get()
        {
            var infoFromCache = await CacheService.GetRecord<KonferencijaBasicInfoDto>(KonferencijaBasicInfoCacheKey);

            if (infoFromCache != null)
            {
                return infoFromCache;
            }

            var konferencija = await KonferencijaService.GetKonferencijaDetails();

            if (konferencija == null)
            {
                throw new Exception("Konferencija not found");
            }

            var konferencijaInfo = konferencija.ToKonferencijaBasicInfoDto();

            await CacheService.SetRecord(KonferencijaBasicInfoCacheKey, konferencijaInfo);

            return konferencijaInfo;
        }
    }
}
