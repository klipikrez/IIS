using IIS_API.Domain;
using Microsoft.EntityFrameworkCore;

namespace IIS_API.DataAccess
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Konferencija> Konferencijas { get; set; }
        public DbSet<Dan> Dans { get; set; }
        public DbSet<Predavanje> Predavanjes { get; set; }
        public DbSet<Predavac> Predavacs { get; set; }
        public DbSet<Drzava> Drzavas { get; set; }
        public DbSet<Prijava> Prijavas { get; set; }
        public DbSet<PrijavaDan> PrijavaDans { get; set; }
        public DbSet<PromoKod> PromoKods { get; set; }
        public DbSet<Valuta> Valutas { get; set; }
        public DbSet<PrijavaCreationRequestError> PrijavaCreationRequestErrors { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Konferencija>()
                .HasMany(x => x.Dans)
                .WithOne(x => x.Konferencija)
                .HasForeignKey(x => x.KonferencijaID)
                .OnDelete(DeleteBehavior.Restrict);

            //Isto kao gornje, ali sa druge strane relacije
            //modelBuilder.Entity<Dan>()
            //    .HasOne(x => x.Konferencija)
            //    .WithMany(x => x.Dans)
            //    .HasForeignKey(x => x.KonferencijaID)
            //    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Drzava>()
                .HasIndex(x => x.Naziv)
                .IsUnique();

            modelBuilder.Entity<PromoKod>()
                .HasIndex(x => x.Kod)
                .IsUnique();

            modelBuilder.Entity<Valuta>()
                .HasIndex(x => x.Naziv)
                .IsUnique();

            modelBuilder.Entity<Valuta>()
                .HasIndex(x => x.Kod)
                .IsUnique();

            modelBuilder.Entity<Predavanje>()
                .Property(x => x.TipPredavanja)
                .HasConversion<string>(
                    x => x.ToString(),
                    x => Enum.Parse<TipPredavanja>(x)
                );

            modelBuilder.Entity<Predavanje>()
                .Property(x => x.Tema)
                .HasMaxLength(30);

            modelBuilder.Entity<Predavanje>()
                .HasIndex(x => x.Tema)
                .IsUnique();

            modelBuilder.Entity<Predavanje>()
               .HasOne(pv => pv.Dan)
               .WithMany(d => d.Predavanjes)
               .HasForeignKey(pv => pv.DanID)
               .OnDelete(DeleteBehavior.Restrict);

            //veza vise - vise => kreira se posebna tabela PredavacPredavanje i nema potrebe da se pise kod za kreiranje te tabele, jer EF sam to kreira
            //modelBuilder.Entity<Predavanje>()
            //    .HasMany(p => p.Predavacs)
            //    .WithMany(p => p.Predavanjes)
            //    .UsingEntity(j => j.ToTable("PredavacPredavanje"));

            modelBuilder.Entity<Prijava>()
                .HasIndex(x => x.Sifra)
                .IsUnique();

            modelBuilder.Entity<Prijava>()
                .HasOne(x => x.Valuta)
                .WithMany()
                .HasForeignKey(x => x.ValutaID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Prijava>()
                .HasOne(x => x.Drzava)
                .WithMany()
                .HasForeignKey(x => x.DrzavaID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Prijava>()
                .HasOne(x => x.KreiranPromoKod)
                .WithOne(x => x.KreiranPrijava)
                .HasForeignKey<Prijava>(x => x.KreiranPromoKodID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Prijava>()
                .HasOne(x => x.IskoriscenPromoKod)
                .WithOne(x => x.IskoriscenPrijava)
                .HasForeignKey<Prijava>(x => x.IskoriscenPromoKodID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Dan>()
                .HasMany(x => x.PrijavaDans)
                .WithOne(x => x.Dan)
                .HasForeignKey(x => x.DanID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PrijavaDan>()
                .HasIndex(x => new { x.PrijavaID, x.DanID })
                .IsUnique();
        }
    }
}
