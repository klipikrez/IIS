using Microsoft.EntityFrameworkCore;
using ZeleznicaAPI.Models;

namespace IIS_Backend
{
    public class Context : DbContext
    {
        private readonly IConfiguration _configuration;
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Stanica> Stanice => Set<Stanica>();
        public DbSet<VrstaLinije> VrsteLinija => Set<VrstaLinije>();
        public DbSet<Linija> Linije => Set<Linija>();
        public DbSet<Stajaliste> Stajalista => Set<Stajaliste>();
        public DbSet<Polazak> Polasci => Set<Polazak>();
        public DbSet<Promocija> Promocije => Set<Promocija>();
        public DbSet<PromocijaVaziZaLiniju> PromocijeVaziZaLinije => Set<PromocijaVaziZaLiniju>();


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                optionsBuilder.UseSqlServer(connectionString);
            }


        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Stanica>(e =>
            {
                e.ToTable("Stanica");
                e.HasKey(x => x.Id);
                e.Property(x => x.Naziv).HasMaxLength(150).IsRequired();
                e.Property(x => x.Naselje).HasMaxLength(150);
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            });

            modelBuilder.Entity<VrstaLinije>(e =>
            {
                e.ToTable("VrstaLinije");
                e.HasKey(x => x.Id);
                e.Property(x => x.Naziv).HasMaxLength(100).IsRequired();
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            });

            modelBuilder.Entity<Linija>(e =>
            {
                e.ToTable("Linija", t => t.HasCheckConstraint(
                    "CK_Linija_RazliciteStanice",
                    "[PolaznaStanicaId] <> [DolaznaStanicaId]"));
                e.HasKey(x => x.Id);
                e.Property(x => x.Naziv).HasMaxLength(150).IsRequired();
                e.Property(x => x.Opis).HasMaxLength(500);
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();

                e.HasOne(x => x.PolaznaStanica).WithMany(x => x.PolazneLinije)
                    .HasForeignKey(x => x.PolaznaStanicaId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.DolaznaStanica).WithMany(x => x.DolazneLinije)
                    .HasForeignKey(x => x.DolaznaStanicaId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.VrstaLinije).WithMany(x => x.Linije)
                    .HasForeignKey(x => x.VrstaLinijeId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Stajaliste>(e =>
            {
                e.ToTable("Stajalista", t => t.HasCheckConstraint(
                    "CK_Stajaliste_Redosled", "[Redosled] > 0"));
                e.HasKey(x => new { x.LinijaId, x.StanicaId });
                e.HasOne(x => x.Linija).WithMany(x => x.Stajalista)
                    .HasForeignKey(x => x.LinijaId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Stanica).WithMany(x => x.Stajalista)
                    .HasForeignKey(x => x.StanicaId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.LinijaId, x.Redosled }).IsUnique();
            });

            modelBuilder.Entity<Polazak>(e =>
            {
                e.ToTable("Polazak", t => t.HasCheckConstraint(
                    "CK_Polazak_Vreme", "[VremeDolaska] > [VremePolaska]"));
                e.HasKey(x => x.Id);
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();
                e.HasOne(x => x.Linija).WithMany(x => x.Polasci)
                    .HasForeignKey(x => x.LinijaId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Promocija>(e =>
            {
                e.ToTable("Promocija", t =>
                {
                    t.HasCheckConstraint("CK_Promocija_Popust",
                        "[ProcenatPopusta] > 0 AND [ProcenatPopusta] <= 100");
                    t.HasCheckConstraint("CK_Promocija_Datum", "[DatumDo] >= [DatumOd]");
                });
                e.HasKey(x => x.Id);
                e.Property(x => x.Naziv).HasMaxLength(150).IsRequired();
                e.Property(x => x.Opis).HasMaxLength(500);
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();
                e.Property(x => x.ProcenatPopusta).HasPrecision(5, 2);
            });

            modelBuilder.Entity<PromocijaVaziZaLiniju>(e =>
            {
                e.ToTable("PromocijaVaziZaLiniju");
                e.HasKey(x => new { x.LinijaId, x.PromocijaId });
                e.HasOne(x => x.Linija).WithMany(x => x.Promocije)
                    .HasForeignKey(x => x.LinijaId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Promocija).WithMany(x => x.Linije)
                    .HasForeignKey(x => x.PromocijaId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
