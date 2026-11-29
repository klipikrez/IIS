using IIS_API_Portal.Domain;
using Microsoft.EntityFrameworkCore;

namespace IIS_API_Portal.DataAccess;

public class Context(DbContextOptions<Context> options) : DbContext(options)
{
    public DbSet<PrijavePoDanu> PrijavePoDanu => Set<PrijavePoDanu>();
    public DbSet<PrijavePoDrzavi> PrijavePoDrzavi => Set<PrijavePoDrzavi>();
}
