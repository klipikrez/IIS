using IIS_Backend.DTOs;

namespace IIS_Backend.Services
{
    public interface IExchangeRateService
    {
        Task<ExchangeRateDto> GetExchangeRateAsync(
            string from,
            string to
        );
    }
}
