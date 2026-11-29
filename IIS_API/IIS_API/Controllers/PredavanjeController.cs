using FluentValidation;
using IIS_API.Caching;
using IIS_API.DTOs.Predavanje;
using IIS_API.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace IIS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredavanjeController : ControllerBase
    {
        public IPredavanjeService PredavanjeService { get; }
        public IValidator<CreatePredavanjeDTO> CreatePredavanjeValidator { get; }
        public IValidator<UpdatePredavanjeDTO> UpdatePredavanjeValidator { get; }
        public ICacheService CacheService { get; }

        public PredavanjeController(IPredavanjeService predavanjeService,
                                    IValidator<CreatePredavanjeDTO> createPredavanjeValidator,
                                    IValidator<UpdatePredavanjeDTO> updatePredavanjeValidator,
                                    ICacheService cacheService)
        {
            PredavanjeService = predavanjeService;
            CreatePredavanjeValidator = createPredavanjeValidator;
            UpdatePredavanjeValidator = updatePredavanjeValidator;
            CacheService = cacheService;
        }

        // GET: api/<PredavanjeController>
        [HttpGet]
        public async Task<IEnumerable<GetPredavanjeDTO>> Get()
        {
            var predavanja = await PredavanjeService.GetAll();
            return predavanja.Select(predavanje => predavanje.ToGetPredavanjeDTO());
        }

        // GET api/<PredavanjeController>/5
        [HttpGet("{id}")]
        public async Task<GetPredavanjeDetailsDTO?> Get(int id)
        {
            var predavanje = await PredavanjeService.GetById(id);
            return predavanje?.ToGetPredavanjeDetailsDTO();
        }

        // POST api/<PredavanjeController>
        [HttpPost]
        public async Task<Results<Created<GetPredavanjeDTO>, BadRequest<IDictionary<string, string[]>>>> Post([FromBody] CreatePredavanjeDTO value)
        {
            var validationResult = await CreatePredavanjeValidator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return TypedResults.BadRequest(validationResult.ToDictionary());
            }

            var predavanje = value.ToPredavanje();
            var createdPredavanje = await PredavanjeService.Create(predavanje, value.PredavacIDs);
            await CacheService.DeleteRecord(KonferencijaController.KonferencijaBasicInfoCacheKey); 

            return TypedResults.Created($"/api/predavanje/{createdPredavanje.ID}", createdPredavanje.ToGetPredavanjeDTO());
        }

        // PUT api/<PredavanjeController>/5
        [HttpPut("{id}")]
        public async Task<Results<Ok<GetPredavanjeDTO>, BadRequest<IDictionary<string, string[]>>>> Put(int id, [FromBody] UpdatePredavanjeDTO value)
        {
            var validationResult = await UpdatePredavanjeValidator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return TypedResults.BadRequest(validationResult.ToDictionary());
            }

            var predavanje = value.ToPredavanje();
            predavanje.ID = id;
            var updatedPredavanje = await PredavanjeService.Update(predavanje, value.PredavacIDs);
            await CacheService.DeleteRecord(KonferencijaController.KonferencijaBasicInfoCacheKey); 

            return TypedResults.Ok(updatedPredavanje.ToGetPredavanjeDTO());
        }

        // DELETE api/<PredavanjeController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await PredavanjeService.Delete(id);
            await CacheService.DeleteRecord(KonferencijaController.KonferencijaBasicInfoCacheKey);
        }
    }
}
