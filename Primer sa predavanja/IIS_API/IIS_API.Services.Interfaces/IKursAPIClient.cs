using System.Text.Json.Serialization;

namespace IIS_API.Services.Interfaces
{
    public interface IKursAPIClient
    {
        Task<KursResponse?> GetKursAsync(string code);

        Task<KursRateResponse?> GetKursRateAsync(string code);
    }

    public class KursResponse
    {
        public string Code { get; set; }
        public int Number { get; set; }
        public string Country { get; set; }
        public DateTime Since { get; set; }
        public DateTime Until { get; set; }
    }


    public class KursRateResponse
    {
        [JsonPropertyName("cash_sell")] public decimal CashSell { get; set; }
    }
}
