using System.Text.Json;
using FluentValidation;
using IIS_API.Domain.Events;
using IIS_API.DTOs.Prijava;
using IIS_API.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace IIS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrijavaController : ControllerBase
    {
        public const string PrijavaCreateQueueName = "prijava_create_queue";

        public IPrijavaService PrijavaService { get; }
        public IValidator<CreatePrijavaDTO> CreatePrijavaValidator { get; }
        public IValidator<PonistiPrijavuDTO> PonistiPrijavuValidator { get; }
        public ISubscriber Subscriber { get; }

        private readonly ILogger<PrijavaController> _logger;

        public PrijavaController(IPrijavaService prijavaService,
                                 IValidator<CreatePrijavaDTO> createPrijavaValidator,
                                 IValidator<PonistiPrijavuDTO> ponistiPrijavuValidator,
                                 IConnectionMultiplexer redisConnectionMultiplexer,
                                 ILogger<PrijavaController> logger)
        {
            PrijavaService = prijavaService;
            CreatePrijavaValidator = createPrijavaValidator;
            PonistiPrijavuValidator = ponistiPrijavuValidator;
            Subscriber = redisConnectionMultiplexer.GetSubscriber();
            _logger = logger;
        }

        [HttpGet]
        public async Task<GetPrijavaDTO?> Get([FromQuery] string email, [FromQuery] string sifra)
        {
            var prijava = await PrijavaService.GetByEmailAndSifra(email, sifra);

            return prijava?.ToGetPrijavaDTO();
        }

        [HttpGet("error")]
        public async Task<PrijavaCreationErrorDto?> GetError([FromQuery] string email, [FromQuery] string sifra)
        {
            var prijavaError = await PrijavaService.GetPrijavaError(email, sifra);

            return prijavaError?.ToDto();
        }

        [HttpPost("Create")]
        public async Task<Results<Accepted<CreatePrijavaResponseMessage>, BadRequest<IDictionary<string, string[]>>>> Post([FromBody] CreatePrijavaDTO createPrijavaDto)
        {
            var validationResult = await CreatePrijavaValidator.ValidateAsync(createPrijavaDto);
            if (!validationResult.IsValid)
            {
                return TypedResults.BadRequest(validationResult.ToDictionary());
            }

            var sifra = Guid.NewGuid().ToString().Substring(0, 8);
            var createPrijavaMessage = createPrijavaDto.ToCreatePrijavaRequestMessage(sifra);

            var receivers = await Subscriber.PublishAsync(RedisChannel.Literal(PrijavaCreateQueueName), JsonSerializer.Serialize(createPrijavaMessage));

            if (receivers > 0)
            {
                _logger.LogInformation("Zahtev za prijavu {Sifra} ({Email}) poslat na {Channel}, primilo ga je {Receivers} pretplatnika",
                    sifra, createPrijavaDto.Email, PrijavaCreateQueueName, receivers);
            }
            else
            {
                _logger.LogWarning("Zahtev za prijavu {Sifra} ({Email}) poslat na {Channel}, ali niko nije pretplacen - zahtev je izgubljen",
                    sifra, createPrijavaDto.Email, PrijavaCreateQueueName);
            }

            return TypedResults.Accepted($"/api/prijava?email={Uri.EscapeDataString(createPrijavaDto.Email)}&sifra={sifra}", new CreatePrijavaResponseMessage()
            {
                Email = createPrijavaDto.Email,
                Sifra = sifra
            });
        }

        [HttpPut]
        public void Put([FromBody] UpdatePrijavaDTO updatePrijavaDto)
        {
            //TODO: implementirati
        }

        [HttpPost("Ponisti")]
        public async Task<Results<Ok, BadRequest<IDictionary<string, string[]>>>> Ponisti([FromBody] PonistiPrijavuDTO ponistiPrijavuDto)
        {
            var validationResult = await PonistiPrijavuValidator.ValidateAsync(ponistiPrijavuDto);
            if (!validationResult.IsValid)
            {
                return TypedResults.BadRequest(validationResult.ToDictionary());
            }

            var prijava = await PrijavaService.Ponisti(ponistiPrijavuDto.Email, ponistiPrijavuDto.Sifra);

            await Subscriber.PublishAsync(RedisChannel.Literal(PrijavaEvent.ChannelName), JsonSerializer.Serialize(new PrijavaEvent()
            {
                EventDate = DateTime.Now,
                EventType = PrijavaEvent.PrijavaCancelledEventType,
                Data = JsonSerializer.Serialize(new PrijavaCancelledEventData()
                {
                    Drzava = prijava.Drzava.Naziv,
                    PrijavaID = prijava.ID,
                    CancelledAt = DateTime.Now
                })
            }));

            return TypedResults.Ok();
        }
    }
}
