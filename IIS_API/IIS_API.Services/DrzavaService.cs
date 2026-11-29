using IIS_API.DataAccess;
using IIS_API.Domain;
using IIS_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IIS_API.Services
{
    public class DrzavaService : IDrzavaService
    {
        public Context Context { get; }

        public DrzavaService(Context context)
        {
            Context = context;
        }

        public Task<List<Drzava>> GetAll()
        {
            return Context.Drzavas
                .ToListAsync();
        }
    }
}
