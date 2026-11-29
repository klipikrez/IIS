using IIS_API.DataAccess;
using IIS_API.Domain;
using IIS_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IIS_API.Services
{
    public class PredavacService : IPredavacService
    {
        public Context Context { get; }

        public PredavacService(Context context)
        {
            Context = context;
        }

        public Task<List<Predavac>> GetAll()
        {
            return Context.Predavacs
                //.Include(x => x.Predavanjes)
                .ToListAsync();
        }

        public Task<Predavac?> GetById(long id)
        {
            return Context.Predavacs
                .FirstOrDefaultAsync(x => x.ID == id);
        }

        public async Task<Predavac> Create(Predavac predavac)
        {
            if (predavac.ID != 0)
            {
                throw new Exception("Novi predavac ne sme imati postojeci ID prilikom kreiranja.");
            }

            if (predavac.Predavanjes.Count > 0)
            {
                throw new Exception("Novi predavac ne sme imati vezana predavanja prilikom kreiranja.");
            }

            Context.Predavacs.Add(predavac);
            await Context.SaveChangesAsync();
            return predavac;
        }

        public async Task<Predavac> Update(Predavac predavac)
        {
            var predavacFromDb = await Context.Predavacs
                .FirstOrDefaultAsync(x => x.ID == predavac.ID);

            if (predavacFromDb == null)
            {
                throw new Exception("Predavac not found");
            }

            predavacFromDb.Ime = predavac.Ime;
            predavacFromDb.Prezime = predavac.Prezime;

            await Context.SaveChangesAsync();

            return predavacFromDb;
        }

        public async Task Delete(long id)
        {
            var predavacFromDb = await Context.Predavacs
                .Include(x => x.Predavanjes)
                .FirstOrDefaultAsync(x => x.ID == id);

            if (predavacFromDb == null)
            {
                throw new Exception("Predavac not found");
            }

            if (predavacFromDb.Predavanjes.Count > 0)
            {
                throw new Exception("Brisanje predavaca koji drzi predavanja nije moguce.");
            }

            Context.Predavacs.Remove(predavacFromDb);
            await Context.SaveChangesAsync();
        }
    }

}
