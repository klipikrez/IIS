using FluentValidation;
using IIS_API.Caching;
using IIS_API.DTOs.Dan;
using IIS_API.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace IIS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DanController : ControllerBase
    {
        public IDanService DanService { get; }
        public IValidator<CreateDanDto> CreateDanValidator { get; }
        public IValidator<UpdateDanDto> UpdateDanValidator { get; }
        public ICacheService CacheService { get; }

        public DanController(IDanService danService,
                             IValidator<CreateDanDto> createDanValidator,
                             IValidator<UpdateDanDto> updateDanValidator,
                             ICacheService cacheService)
        {
            DanService = danService;
            CreateDanValidator = createDanValidator;
            UpdateDanValidator = updateDanValidator;
            CacheService = cacheService;
        }

        // GET: api/<DanController>
        [HttpGet]
        public async Task<IEnumerable<GetDanDto>> Get()
        {
            var dani = await DanService.GetAll();
            return dani.Select(dan => dan.ToGetDanDTO());
        }

        // GET api/<DanController>/5
        [HttpGet("{id}")]
        public async Task<GetDanDto?> Get(int id)
        {
            var dan = await DanService.GetById(id);
            return dan?.ToGetDanDTO();
        }

        // POST api/<DanController>
        [HttpPost]
        public async Task<Results<Created<GetDanDto>, BadRequest<IDictionary<string, string[]>>>> Post([FromBody] CreateDanDto value)
        {
            var validationResult = await CreateDanValidator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return TypedResults.BadRequest(validationResult.ToDictionary());
            }

            var dan = value.ToDan();
            var createdDan = await DanService.Create(dan);
            await CacheService.DeleteRecord(KonferencijaController.KonferencijaBasicInfoCacheKey);

            return TypedResults.Created($"/api/dan/{createdDan.ID}", createdDan.ToGetDanDTO());
        }

        // PUT api/<DanController>/5
        [HttpPut("{id}")]
        public async Task<Results<Ok<GetDanDto>, BadRequest<IDictionary<string, string[]>>>> Put(int id, [FromBody] UpdateDanDto value)
        {
            var validationResult = await UpdateDanValidator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return TypedResults.BadRequest(validationResult.ToDictionary());
            }

            var dan = value.ToDan();
            dan.ID = id;
            var updatedDan = await DanService.Update(dan);
            await CacheService.DeleteRecord(KonferencijaController.KonferencijaBasicInfoCacheKey);

            return TypedResults.Ok(updatedDan.ToGetDanDTO());
        }

        // DELETE api/<DanController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await DanService.Delete(id);
            await CacheService.DeleteRecord(KonferencijaController.KonferencijaBasicInfoCacheKey); 
        }
    }
}
