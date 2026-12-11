using IIS_A2_Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace IIS_A2_Backend
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options)
            : base(options)
        {
        }

        public DbSet<ProdataPretplatnaKarta> ProdatePretplatneKarte
            => Set<ProdataPretplatnaKarta>();

        public DbSet<KreiranaRezervacija> KreiraneRezervacije
            => Set<KreiranaRezervacija>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProdataPretplatnaKarta>(e =>
            {
                e.ToTable("ProdataPretplatnaKarta", t =>
                {
                    t.HasCheckConstraint("CK_ProdataPretplatnaKarta_Cena", "[UkupnaCena] >= 0");
                    t.HasCheckConstraint("CK_ProdataPretplatnaKarta_Trajanje", "[TrajanjeDana] IN (7, 14, 30)");
                    t.HasCheckConstraint("CK_ProdataPretplatnaKarta_Datumi", "[DatumIsteka] >= [DatumPocetka]");
                });

                e.HasKey(x => x.Id);
                e.Property(x => x.Id).ValueGeneratedOnAdd();
                e.HasIndex(x => x.PretplatnaKartaId).IsUnique();
                e.HasIndex(x => x.DatumKupovine);
                e.Property(x => x.UkupnaCena).HasPrecision(12, 2);
                e.Property(x => x.ValutaOznaka).HasColumnType("char(3)").IsRequired();
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();
                e.Property(x => x.DatumEvidentiranja).HasDefaultValueSql("SYSDATETIME()");
            });

            modelBuilder.Entity<KreiranaRezervacija>(e =>
            {
                e.ToTable("KreiranaRezervacija", t =>
                {
                    t.HasCheckConstraint("CK_KreiranaRezervacija_UkupnaCena", "[UkupnaCena] IS NULL OR [UkupnaCena] >= 0");
                });

                e.HasKey(x => x.Id);
                e.Property(x => x.Id).ValueGeneratedOnAdd();
                e.HasIndex(x => x.RezervacijaId).IsUnique();
                e.HasIndex(x => x.DatumKreiranja);
                e.Property(x => x.UkupnaCena).HasPrecision(12, 2);
                e.Property(x => x.Status).HasMaxLength(50).IsRequired();
                e.Property(x => x.DatumEvidentiranja).HasDefaultValueSql("SYSDATETIME()");
            });
        }
    }
}
