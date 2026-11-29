using IIS_API.Domain;

namespace IIS_API.Services.Interfaces
{
    public interface IPredavanjeService
    {
        public Task<List<Predavanje>> GetAll();
        public Task<Predavanje?> GetById(long id);
        public Task<Predavanje> Create(Predavanje predavanje, List<long> predavacIDs);
        public Task<Predavanje> Update(Predavanje predavanje, List<long> predavacIDs);
        public Task Delete(long id);
    }
}
