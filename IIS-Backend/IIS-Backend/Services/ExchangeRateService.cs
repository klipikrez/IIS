namespace IIS_Backend.Services
{
    using IIS_Backend.DTOs;
    using StackExchange.Redis;
    using System.Text.Json;

    public class ExchangeRateService : IExchangeRateService
    {
        private readonly IDatabase _redis;
        private readonly HttpClient _httpClient;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private const int CacheExpirationMinutes = 30;

        public ExchangeRateService(
            IConnectionMultiplexer redis,
            HttpClient httpClient)
        {
            _redis = redis.GetDatabase();
            _httpClient = httpClient;
        }

        public async Task<ExchangeRateDto> GetExchangeRateAsync(
            string from,
            string to)
        {
            from = from.ToUpperInvariant();
            to = to.ToUpperInvariant();

            // 1. Kreiranje Redis ključa
            string cacheKey = $"exchange:rate:{from}:{to}";

            // 2. Provera Redis cache-a
            var cachedRate = await _redis.StringGetAsync(cacheKey);

            if (cachedRate.HasValue)
            {
                var cachedExchangeRate = JsonSerializer.Deserialize<ExchangeRateDto>(
                    cachedRate.ToString(),
                    JsonOptions);

                if (IsValidExchangeRate(cachedExchangeRate))
                {
                    return cachedExchangeRate!;
                }
            }

            // 3. Pozivanje eksternog API-ja
            string url =
                $"https://api.frankfurter.dev/v2/rate/{from}/{to}";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            // 4. Čitanje odgovora
            var json = await response.Content.ReadAsStringAsync();

            var externalRate =
                JsonSerializer.Deserialize<ExchangeRateDto>(json, JsonOptions);

            if (externalRate == null || !IsValidExchangeRate(externalRate))
            {
                throw new InvalidDataException("Invalid exchange rate response.");
            }

            // 5. Mapiranje u naš DTO
            var exchangeRate = new ExchangeRateDto
            {
                Base = externalRate.Base,
                Quote = externalRate.Quote,
                Rate = externalRate.Rate,
                Date = externalRate.Date
            };

            // 6. Čuvanje u Redis na 30 minuta
            var serializedRate =
                JsonSerializer.Serialize(exchangeRate, JsonOptions);

            await _redis.StringSetAsync(
                cacheKey,
                serializedRate,
                TimeSpan.FromMinutes(CacheExpirationMinutes)
            );

            // 7. Vraćanje kursa
            return exchangeRate;
        }

        private static bool IsValidExchangeRate(ExchangeRateDto? exchangeRate)
        {
            return exchangeRate != null &&
                   !string.IsNullOrWhiteSpace(exchangeRate.Base) &&
                   !string.IsNullOrWhiteSpace(exchangeRate.Quote) &&
                   exchangeRate.Rate > 0 &&
                   exchangeRate.Date != default;
        }
    }
}
