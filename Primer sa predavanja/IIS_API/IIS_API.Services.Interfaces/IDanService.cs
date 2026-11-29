using IIS_API.Domain;

namespace IIS_API.Services.Interfaces
{
    public interface IDanService
    {
        public Task<List<Dan>> GetAll();
        public Task<Dan?> GetById(long id);
        public Task<Dan> Create(Dan dan);
        public Task<Dan> Update(Dan dan);
        public Task Delete(long id);
    }
}
