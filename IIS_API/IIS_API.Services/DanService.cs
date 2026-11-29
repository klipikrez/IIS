using IIS_API.DataAccess;
using IIS_API.Domain;
using IIS_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IIS_API.Services
{
    public class DanService : IDanService
    {
        public Context Context { get; }

        public DanService(Context context)
        {
            Context = context;
        }

        public Task<List<Dan>> GetAll()
        {
            return Context.Dans
                //.Include(x => x.Predavanjes)
                .ToListAsync();
        }

        public Task<Dan?> GetById(long id)
        {
            return Context.Dans
                .FirstOrDefaultAsync(x => x.ID == id);
        }

        public async Task<Dan> Create(Dan dan)
        {
            var konferencija = await Context.Konferencijas.FirstOrDefaultAsync();

            if (konferencija == null)
            {
                throw new Exception("Konferencija not found");
            }

            dan.KonferencijaID = konferencija.ID;

            Context.Dans.Add(dan);
            await Context.SaveChangesAsync();
            return dan;
        }

        public async Task<Dan> Update(Dan dan)
        {
            var danFromDb = await Context.Dans
                //.Include(x => x.PrijavaDans) //dovlaci sve podatke svih prijava za taj dan
                .FirstOrDefaultAsync(x => x.ID == dan.ID);

            if (danFromDb == null)
            {
                throw new Exception("Dan not found");
            }

            if (danFromDb.Datum <= DateTime.Now)
            {
                throw new Exception("Izmena dana koji je prosao nije moguca.");
            }

            if (await Context.PrijavaDans.AnyAsync(x => x.DanID == dan.ID))
            {
                throw new Exception("Izmena dana koji sadrzi prijave nije moguca.");
            }

            danFromDb.Datum = dan.Datum;
            danFromDb.Naziv = dan.Naziv;
            danFromDb.Opis = dan.Opis;
            danFromDb.Cena = dan.Cena;
            danFromDb.Kapacitet = dan.Kapacitet;

            await Context.SaveChangesAsync();

            return danFromDb;
        }

        public async Task Delete(long id)
        {
            var danFromDb = await Context.Dans
                //.Include(x => x.PrijavaDans)
                .FirstOrDefaultAsync(x => x.ID == id);

            if (danFromDb == null)
            {
                throw new Exception("Dan not found");
            }

            try
            {
                //Context.RemoveRange(danFromDb.PrijavaDans);
                Context.Dans.Remove(danFromDb);
                await Context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Brisanje dana koji sadrzi prijave ili predavanja nije moguce.");
            }
        }
    }

}
