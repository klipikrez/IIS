using IIS_API.Domain;

namespace IIS_API.Services.Interfaces
{
    public interface IKonferencijaService
    {
        public Task<Konferencija?> GetKonferencijaDetails();
    }
}
