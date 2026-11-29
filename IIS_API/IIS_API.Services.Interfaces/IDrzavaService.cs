using IIS_API.Domain;

namespace IIS_API.Services.Interfaces
{
    public interface IDrzavaService
    {
        public Task<List<Drzava>> GetAll();
    }
}
