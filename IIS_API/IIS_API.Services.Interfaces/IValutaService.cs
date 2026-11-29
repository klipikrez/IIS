using IIS_API.Domain;

namespace IIS_API.Services.Interfaces
{
    public interface IValutaService
    {
        public Task<List<Valuta>> GetAll();
    }
}
