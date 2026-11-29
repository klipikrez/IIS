using IIS_API.Services.Interfaces;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace IIS_API.Services
{
    public class KursAPISettings
    {
        public const string SectionName = "KursAPI";
        public string BaseUrl { get; set; }
    }

    // implementacija klijenta za web servis kursa
    public class KursAPIClient : IKursAPIClient
    {
        private readonly HttpClient _httpClient;
        private readonly KursAPISettings _settings;

        // HttpClient ubacuje IHttpClientFactory (registrovano sa AddHttpClient u Program.cs)
        // IOptions<KursAPISettings> ubacuje konfiguracija (registrovano sa Configure<KursAPISettings> u Program.cs)
        public KursAPIClient(HttpClient httpClient, IOptions<KursAPISettings> settings)
        {
            _httpClient = httpClient;
            _settings = settings.Value;
        }

        public async Task<KursResponse?> GetKursAsync(string code)
        {
            var response = await _httpClient.GetAsync($"{_settings.BaseUrl}{code}");
            response.EnsureSuccessStatusCode(); // baca HttpRequestException ako status nije 2xx
            return await response.Content.ReadFromJsonAsync<KursResponse>();
        }

        public async Task<KursRateResponse?> GetKursRateAsync(string code)
        {
            var response = await _httpClient.GetAsync($"{_settings.BaseUrl}{code}/rates/today");
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<KursRateResponse>();
        }
    }
}
