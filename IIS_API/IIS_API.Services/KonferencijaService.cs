using IIS_API.DataAccess;
using IIS_API.Domain;
using IIS_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IIS_API.Services
{
    public class KonferencijaService : IKonferencijaService
    {
        public Context Context { get; }

        public KonferencijaService(Context context)
        {
            Context = context;
        }
        public Task<Konferencija?> GetKonferencijaDetails()
        {
            return Context.Konferencijas
                .Include(x => x.Dans)
                    .ThenInclude(x => x.Predavanjes)
                        .ThenInclude(x => x.Predavacs)
                .FirstOrDefaultAsync();
        }
    }
}
