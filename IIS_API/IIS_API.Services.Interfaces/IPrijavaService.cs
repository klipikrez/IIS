using IIS_API.Domain;

namespace IIS_API.Services.Interfaces
{
    public interface IPrijavaService
    {
        Task<Prijava?> GetByEmailAndSifra(string email, string sifra);
        Task<Prijava> Create(Prijava prijava, List<long> danIDs, string? promoKod);
        Task<Prijava> Ponisti(string email, string sifra);
        Task<PrijavaCreationRequestError?> GetPrijavaError(string email, string sifra);
    }
}
