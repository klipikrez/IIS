using IIS_API.DataAccess;
using IIS_API.Domain;
using IIS_API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IIS_API.Services
{
    public class ValutaService : IValutaService
    {
        public Context Context { get; }

        public ValutaService(Context context)
        {
            Context = context;
        }

        public Task<List<Valuta>> GetAll()
        {
            return Context.Valutas
                .ToListAsync();
        }
    }
}
