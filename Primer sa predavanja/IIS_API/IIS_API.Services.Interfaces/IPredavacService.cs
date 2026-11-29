using IIS_API.Domain;

namespace IIS_API.Services.Interfaces
{
    public interface IPredavacService
    {
        public Task<List<Predavac>> GetAll();
        public Task<Predavac?> GetById(long id);
        public Task<Predavac> Create(Predavac predavac);
        public Task<Predavac> Update(Predavac predavac);
        public Task Delete(long id);
    }
}
