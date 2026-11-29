using IIS_API.DataAccess;
using IIS_API.Domain;
using IIS_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IIS_API.Services
{
    public class PredavanjeService : IPredavanjeService
    {
        public Context Context { get; }

        public PredavanjeService(Context context)
        {
            Context = context;
        }

        public Task<List<Predavanje>> GetAll()
        {
            return Context.Predavanjes
                .ToListAsync();
        }

        public Task<Predavanje?> GetById(long id)
        {
            return Context.Predavanjes
                .Include(x => x.Predavacs)
                .Include(x => x.Dan)
                .FirstOrDefaultAsync(x => x.ID == id);
        }

        public async Task<Predavanje> Create(Predavanje predavanje, List<long> predavacIDs)
        {
            if (predavanje.ID != 0)
            {
                throw new Exception("Novo predavanje ne sme imati postojeci ID prilikom kreiranja.");
            }

            if (predavanje.Predavacs.Count > 0)
            {
                throw new Exception("Novo predavanje ne sme imati vezane predavace prilikom kreiranja.");
            }

            if (predavanje.Dan != null)
            {
                throw new Exception("Novo predavanje ne sme imati vezan dan prilikom kreiranja.");
            }

            var dan = await Context.Dans.FirstOrDefaultAsync(x => x.ID == predavanje.DanID);
            if (dan == null)
            {
                throw new Exception("Dan za predavanje nije pronadjen.");
            }

            //uvezi predavace
            foreach (var predavacID in predavacIDs)
            {
                var predavac = await Context.Predavacs.FirstOrDefaultAsync(x => x.ID == predavacID);
                if (predavac == null)
                {
                    throw new Exception($"Predavac sa ID {predavacID} nije pronadjen.");
                }

                predavanje.Predavacs.Add(predavac);
            }

            Context.Predavanjes.Add(predavanje);
            await Context.SaveChangesAsync();
            return predavanje;
        }

        public async Task<Predavanje> Update(Predavanje predavanje, List<long> predavacIDs)
        {
            var predavanjeFromDb = await Context.Predavanjes
                .Include(x => x.Predavacs)
                .FirstOrDefaultAsync(x => x.ID == predavanje.ID);

            if (predavanjeFromDb == null)
            {
                throw new Exception("Predavanje not found");
            }

            var dan = await Context.Dans.FirstOrDefaultAsync(x => x.ID == predavanje.DanID);
            if (dan == null)
            {
                throw new Exception("Dan za predavanje nije pronadjen.");
            }

            //uvezi predavace
            predavanjeFromDb.Predavacs.Clear();
            foreach (var predavacID in predavacIDs)
            {
                var predavac = await Context.Predavacs.FirstOrDefaultAsync(x => x.ID == predavacID);
                if (predavac == null)
                {
                    throw new Exception($"Predavac sa ID {predavacID} nije pronadjen.");
                }

                predavanjeFromDb.Predavacs.Add(predavac);
            }

            predavanjeFromDb.Tema = predavanje.Tema;
            predavanjeFromDb.TipPredavanja = predavanje.TipPredavanja;
            predavanjeFromDb.VremePocetka = predavanje.VremePocetka;
            predavanjeFromDb.TrajanjeUMinutima = predavanje.TrajanjeUMinutima;
            predavanjeFromDb.DanID = predavanje.DanID;

            await Context.SaveChangesAsync();

            return predavanjeFromDb;
        }

        public async Task Delete(long id)
        {
            var predavanjeFromDb = await Context.Predavanjes
                .FirstOrDefaultAsync(x => x.ID == id);

            if (predavanjeFromDb == null)
            {
                throw new Exception("Predavanje not found");
            }

            Context.Predavanjes.Remove(predavanjeFromDb);
            await Context.SaveChangesAsync();
        }
    }

}
