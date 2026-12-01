using Microsoft.EntityFrameworkCore;
using ZeleznicaAPI.Models;

namespace IIS_Backend
{
    public class Context : DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) { }

        public DbSet<Stanica> Stanice => Set<Stanica>();
        // VrstaLinije pripada clanu 2, ali je potrebna kao FK zavisnost za Linija.
        public DbSet<VrstaLinije> VrsteLinija => Set<VrstaLinije>();
        public DbSet<Linija> Linije => Set<Linija>();
        public DbSet<Stajaliste> Stajalista => Set<Stajaliste>();
        public DbSet<Polazak> Polasci => Set<Polazak>();
        public DbSet<Promocija> Promocije => Set<Promocija>();
        public DbSet<PromocijaVaziZaLiniju> PromocijeVaziZaLinije => Set<PromocijaVaziZaLiniju>();
        public DbSet<Vozilo> Vozila => Set<Vozilo>();
        public DbSet<TipMesta> TipoviMesta => Set<TipMesta>();
        public DbSet<Mesto> Mesta => Set<Mesto>();
        public DbSet<Rezervacija> Rezervacije => Set<Rezervacija>();
        public DbSet<RezervisanaMesta> RezervisanaMesta => Set<RezervisanaMesta>();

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
                e.Property(x => x.Opis).HasMaxLength(500);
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
                e.HasMany(x => x.Linije).WithOne(x => x.Promocija)
                    .HasForeignKey(x => x.PromocijaId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PromocijaVaziZaLiniju>(e =>
            {
                e.ToTable("PromocijaVaziZaLiniju");
                e.HasKey(x => new { x.LinijaId, x.PromocijaId });
                e.HasOne(x => x.Linija).WithMany(x => x.Promocije)
                    .HasForeignKey(x => x.LinijaId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Vozilo>(e =>
            {
                e.ToTable("Vozilo");
                e.HasKey(x => x.Id);
                e.Property(x => x.Naziv).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<TipMesta>(e =>
            {
                e.ToTable("TipMesta");
                e.HasKey(x => x.Id);
                e.Property(x => x.Naziv).HasMaxLength(80).IsRequired();
            });

            modelBuilder.Entity<Mesto>(e =>
            {
                e.ToTable("Mesta", t => t.HasCheckConstraint("CK_Mesta_Kapacitet", "[Kapacitet] > 0"));
                e.HasKey(x => x.Id);
                e.Property(x => x.Oznaka).HasMaxLength(20).IsRequired();
                e.HasIndex(x => new { x.VoziloId, x.Oznaka }).IsUnique();
                e.HasOne(x => x.Vozilo).WithMany(x => x.Mesta)
                    .HasForeignKey(x => x.VoziloId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.TipMesta).WithMany(x => x.Mesta)
                    .HasForeignKey(x => x.TipMestaId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Rezervacija>(e =>
            {
                e.ToTable("Rezervacija", t =>
                {
                    t.HasCheckConstraint("CK_Rezervacija_BrojPutnika", "[BrojPutnika] > 0");
                    t.HasCheckConstraint("CK_Rezervacija_Rok", "[RokVazenja] >= [DatumKreiranja]");
                });
                e.HasKey(x => x.Id);
                e.Property(x => x.KodRezervacije).HasMaxLength(40).IsRequired();
                e.HasIndex(x => x.KodRezervacije).IsUnique();
                e.Property(x => x.ImePutnika).HasMaxLength(100).IsRequired();
                e.Property(x => x.PrezimePutnika).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(254).IsRequired();
                e.Property(x => x.Status).HasMaxLength(20).IsRequired();
                e.Property(x => x.UkupnaCena).HasPrecision(12, 2);
                e.HasOne(x => x.Polazak).WithMany(x => x.Rezervacije)
                    .HasForeignKey(x => x.PolazakId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Polazak>(e =>
            {
                e.HasOne(x => x.Vozilo).WithMany(x => x.Polasci)
                    .HasForeignKey(x => x.VoziloId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RezervisanaMesta>(e =>
            {
                e.ToTable("RezervisanaMesta", t =>
                    t.HasCheckConstraint("CK_RezervisanaMesta_Kolicina", "[Kolicina] > 0"));
                e.HasKey(x => x.Id);
                e.HasOne(x => x.Rezervacija).WithMany(x => x.RezervisanaMesta)
                    .HasForeignKey(x => x.RezervacijaId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Mesto).WithMany(x => x.Rezervacije)
                    .HasForeignKey(x => x.MestoId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.RezervacijaId, x.MestoId }).IsUnique();
            });
        }
    }
}
