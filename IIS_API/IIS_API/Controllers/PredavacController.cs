using FluentValidation;
using IIS_API.Caching;
using IIS_API.DTOs.Predavac;
using IIS_API.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace IIS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PredavacController : ControllerBase
    {
        public IPredavacService PredavacService { get; }
        public IValidator<CreatePredavacDTO> CreatePredavacValidator { get; }
        public IValidator<UpdatePredavacDTO> UpdatePredavacValidator { get; }
        public IKursAPIClient KursApiClient { get; }
        public ICacheService CacheService { get; }

        public PredavacController(IPredavacService predavacService,
                                  IValidator<CreatePredavacDTO> createPredavacValidator,
                                  IValidator<UpdatePredavacDTO> updatePredavacValidator,
                                  IKursAPIClient kursApiClient,
                                  ICacheService cacheService)
        {
            PredavacService = predavacService;
            CreatePredavacValidator = createPredavacValidator;
            UpdatePredavacValidator = updatePredavacValidator;
            KursApiClient = kursApiClient;
            CacheService = cacheService;
        }

        // GET: api/<PredavacController>
        [HttpGet]
        public async Task<IEnumerable<GetPredavacDTO>> Get()
        {
            var predavaci = await PredavacService.GetAll();
            return predavaci.Select(predavac => predavac.ToGetPredavacDTO());
        }

        // GET api/<PredavacController>/5
        [HttpGet("{id}")]
        public async Task<GetPredavacDTO?> Get(int id)
        {
            var predavac = await PredavacService.GetById(id);
            return predavac?.ToGetPredavacDTO();
        }

        // POST api/<PredavacController>
        [HttpPost]
        public async Task<Results<Created<GetPredavacDTO>, BadRequest<IDictionary<string, string[]>>>> Post([FromBody] CreatePredavacDTO value)
        {
            var validationResult = await CreatePredavacValidator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return TypedResults.BadRequest(validationResult.ToDictionary());
            }

            var created = await PredavacService.Create(value.ToPredavac());
            return TypedResults.Created($"/api/predavac/{created.ID}", created.ToGetPredavacDTO());
        }

        // PUT api/<PredavacController>/5
        [HttpPut("{id}")]
        public async Task<Results<Ok<GetPredavacDTO>, BadRequest<IDictionary<string, string[]>>>> Put(int id, [FromBody] UpdatePredavacDTO value)
        {
            var validationResult = await UpdatePredavacValidator.ValidateAsync(value);
            if (!validationResult.IsValid)
            {
                return TypedResults.BadRequest(validationResult.ToDictionary());
            }

            var predavac = value.ToPredavac();
            predavac.ID = id;
            var updatedPredavac = await PredavacService.Update(predavac);
            await CacheService.DeleteRecord(KonferencijaController.KonferencijaBasicInfoCacheKey); 

            return TypedResults.Ok(updatedPredavac.ToGetPredavacDTO());
        }

        // DELETE api/<PredavacController>/5
        [HttpDelete("{id}")]
        public async Task Delete(int id)
        {
            await PredavacService.Delete(id);
        }

        // endpoint za testiranje web servisa kursa: GET /kurs/eur
        // (ruta pocinje sa "/" pa NE dobija prefiks api/predavac)
        [HttpGet("/kurs/{code}")]
        public async Task<Results<Ok<KursRateResponse>, NotFound>> GetKurs(string code)
        {
            var kursRate = await KursApiClient.GetKursRateAsync(code);

            if (kursRate == null)
            {
                return TypedResults.NotFound();
            }

            return TypedResults.Ok(kursRate);
        }
    }
}
