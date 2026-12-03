namespace IIS_Backend.Controllers
{
    using IIS_Backend.Services;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class ExchangeRateController : ControllerBase
    {
        private readonly IExchangeRateService _exchangeRateService;

        public ExchangeRateController(
            IExchangeRateService exchangeRateService)
        {
            _exchangeRateService = exchangeRateService;
        }

        [HttpGet("rate")]
        public async Task<IActionResult> GetExchangeRate(
            [FromQuery] string from,
            [FromQuery] string to)
        {
            if (string.IsNullOrWhiteSpace(from) ||
                string.IsNullOrWhiteSpace(to))
            {
                return BadRequest("Currency codes are required.");
            }

            try
            {
                var result = await _exchangeRateService
                    .GetExchangeRateAsync(from, to);

                return Ok(result);
            }
            catch (HttpRequestException)
            {
                return StatusCode(
                    503,
                    "External exchange rate service is unavailable."
                );
            }
        }
    }
}
