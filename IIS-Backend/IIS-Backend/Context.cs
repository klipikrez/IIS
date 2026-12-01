using IIS_Backend.Models;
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

        //Moji DBSETOVI (samo da znamo ako treba nesto da se menja
        public DbSet<KategorijaPutnika> KategorijePutnika => Set<KategorijaPutnika>();
        public DbSet<TipPretplate> TipoviPretplate => Set<TipPretplate>();
        public DbSet<Valuta> Valute => Set<Valuta>();
        public DbSet<Putnik> Putnici => Set<Putnik>();
        public DbSet<Cenovnik> Cenovnici => Set<Cenovnik>();
        public DbSet<PretplatnaKarta> PretplatneKarte => Set<PretplatnaKarta>();

        public DbSet<StavkaRezervacije> StavkeRezervacije => Set<StavkaRezervacije>();
        public DbSet<Karta> Karte => Set<Karta>();
        public DbSet<PromoKod> PromoKodovi => Set<PromoKod>();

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
                e.Property(x => x.Opis).HasMaxLength(255);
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

            modelBuilder.Entity<KategorijaPutnika>(e =>
            {
                e.ToTable("KategorijaPutnika", t =>
                {
                    t.HasCheckConstraint("CK_KategorijaPutnika_Godine",
                        "([minimalneGodine] IS NULL OR [minimalneGodine] >= 0) AND " +
                        "([maksimalneGodine] IS NULL OR [maksimalneGodine] >= 0) AND " +
                        "([minimalneGodine] IS NULL OR [maksimalneGodine] IS NULL OR " +
                        "[minimalneGodine] <= [maksimalneGodine])");

                    t.HasCheckConstraint("CK_KategorijaPutnika_Status",
                        "[status] IN (N'Pasivan', N'Aktivan', N'U obradi')");
                });

                e.HasKey(x => x.Id);

                e.Property(x => x.Naziv).HasMaxLength(100).IsRequired();
                e.Property(x => x.Status).HasMaxLength(20).IsRequired()
                    .HasDefaultValue("U obradi");

                e.HasIndex(x => x.Naziv).IsUnique();
            });

            modelBuilder.Entity<TipPretplate>(e =>
            {
                e.ToTable("TipPretplate", t =>
                {
                    t.HasCheckConstraint("CK_TipPretplate_Trajanje",
                        "[trajanjeDana] IN (7, 14, 30)");

                    t.HasCheckConstraint("CK_TipPretplate_Status",
                        "[status] IN (N'Pasivan', N'Aktivan', N'U obradi')");
                });

                e.HasKey(x => x.Id);

                e.Property(x => x.Naziv).HasMaxLength(100).IsRequired();
                e.Property(x => x.Status).HasMaxLength(20).IsRequired()
                    .HasDefaultValue("U obradi");

                e.HasIndex(x => x.Naziv).IsUnique();
            });

            modelBuilder.Entity<Valuta>(e =>
            {
                e.ToTable("Valuta", t =>
                {
                    t.HasCheckConstraint("CK_Valuta_Status",
                        "[status] IN (N'Pasivan', N'Aktivan', N'U obradi')");
                });

                e.HasKey(x => x.Id);

                e.Property(x => x.Naziv).HasMaxLength(100).IsRequired();

                e.Property(x => x.Oznaka)
                    .HasColumnType("char(3)")
                    .IsRequired();

                e.Property(x => x.Status).HasMaxLength(20).IsRequired()
                    .HasDefaultValue("U obradi");

                e.HasIndex(x => x.Oznaka).IsUnique();
            });

            modelBuilder.Entity<Putnik>(e =>
            {
                e.ToTable("Putnik", t =>
                {
                    t.HasCheckConstraint("CK_Putnik_Email",
                        "[email] LIKE N'%_@_%._%'");
                });

                e.HasKey(x => x.Id);

                e.Property(x => x.Ime).HasMaxLength(100).IsRequired();
                e.Property(x => x.Prezime).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(254).IsRequired();

                e.Property(x => x.EmailPotvrdjen)
                    .HasDefaultValue(false);

                e.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<Cenovnik>(e =>
            {
                e.ToTable("Cenovnik", t =>
                {
                    t.HasCheckConstraint("CK_Cenovnik_Cena",
                        "[cena] >= 0");

                    t.HasCheckConstraint("CK_Cenovnik_Datumi",
                        "[datumVazenjaDo] IS NULL OR [datumVazenjaDo] >= [datumVazenjaOd]");

                    t.HasCheckConstraint("CK_Cenovnik_Status",
                        "[status] IN (N'Pasivan', N'Aktivan', N'U obradi')");
                });

                e.HasKey(x => x.Id);

                e.Property(x => x.Cena).HasPrecision(12, 2);

                e.Property(x => x.Status).HasMaxLength(20).IsRequired()
                    .HasDefaultValue("U obradi");
                e.Property(x => x.DatumVazenjaOd)
                    .HasColumnType("date");

                e.Property(x => x.DatumVazenjaDo)
                    .HasColumnType("date");

                e.HasOne(x => x.Linija)
                    .WithMany()
                    .HasForeignKey(x => x.LinijaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.KategorijaPutnika)
                    .WithMany(x => x.Cenovnici)
                    .HasForeignKey(x => x.KategorijaPutnikaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.TipPretplate)
                    .WithMany(x => x.Cenovnici)
                    .HasForeignKey(x => x.TipPretplateId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Valuta)
                    .WithMany(x => x.Cenovnici)
                    .HasForeignKey(x => x.ValutaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PretplatnaKarta>(e =>
            {
                e.ToTable("PretplatnaKarta", t =>
                {
                    t.HasCheckConstraint("CK_PretplatnaKarta_Cena",
                        "[ukupnaCena] >= 0");

                    t.HasCheckConstraint("CK_PretplatnaKarta_Datumi",
                        "[datumIsteka] >= [datumPocetka]");

                    t.HasCheckConstraint("CK_PretplatnaKarta_Status",
                        "[status] IN (N'Istekla', N'Otkazana', N'Pasivna', N'Aktivna')");
                });

                e.HasKey(x => x.Id);

                e.Property(x => x.BrojKarte)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .IsRequired();

                e.Property(x => x.UkupnaCena).HasPrecision(12, 2);

                e.Property(x => x.Status).HasMaxLength(20).IsRequired()
                    .HasDefaultValue("Aktivna");

                e.Property(x => x.DatumKupovine)
                    .HasDefaultValueSql("SYSDATETIME()");

                e.HasIndex(x => x.BrojKarte).IsUnique();

                e.HasOne(x => x.Putnik)
                    .WithMany()
                    .HasForeignKey(x => x.PutnikId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Linija)
                    .WithMany()
                    .HasForeignKey(x => x.LinijaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.TipPretplate)
                    .WithMany(x => x.PretplatneKarte)
                    .HasForeignKey(x => x.TipPretplateId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.KategorijaPutnika)
                    .WithMany(x => x.PretplatneKarte)
                    .HasForeignKey(x => x.KategorijaPutnikaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.Cenovnik)
                    .WithMany(x => x.PretplatneKarte)
                    .HasForeignKey(x => x.CenovnikId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<StavkaRezervacije>(e =>
            {
                e.ToTable("StavkaRezervacije", t =>
                {
                    t.HasCheckConstraint(
                        "CK_StavkaRezervacije_BrojPutnika",
                        "[brojPutnika] > 0");

                    t.HasCheckConstraint(
                        "CK_StavkaRezervacije_JedinicnaCena",
                        "[jedinicnaCena] >= 0");
                });

                e.HasKey(x => x.Id);

                e.Property(x => x.BrojPutnika).IsRequired();

                e.Property(x => x.JedinicnaCena)
                    .HasPrecision(12, 2)
                    .IsRequired();

                e.HasOne(x => x.Rezervacija)
                    .WithMany(x => x.StavkeRezervacije)
                    .HasForeignKey(x => x.RezervacijaId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(x => x.KategorijaPutnika)
                    .WithMany(x => x.StavkeRezervacije)
                    .HasForeignKey(x => x.KategorijaPutnikaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Karta>(e =>
            {
                e.ToTable("Karta", t =>
                {
                    t.HasCheckConstraint(
                        "CK_Karta_Status",
                        "[status] IN (N'Aktivna', N'Ponistena', N'Iskoriscena')");
                });

                e.HasKey(x => x.Id);

                e.Property(x => x.DatumIzdavanja)
                    .HasColumnType("datetime2(0)")
                    .HasDefaultValueSql("SYSDATETIME()")
                    .IsRequired();

                e.Property(x => x.QrKod)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .IsRequired();

                e.HasIndex(x => x.QrKod)
                    .IsUnique();

                // RezervacijaID je UNIQUE, pa je veza 1:1.
                e.HasOne(x => x.Rezervacija)
                    .WithOne(x => x.Karta)
                    .HasForeignKey<Karta>(x => x.RezervacijaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PromoKod>(e =>
            {
                e.ToTable("PromoKod");

                e.HasKey(x => x.Id);

                e.Property(x => x.Kod)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .IsRequired();

                e.Property(x => x.ProcenatPopusta)
                    .HasPrecision(5, 2)
                    .IsRequired();

                e.Property(x => x.DatumKreiranja)
                    .HasColumnType("datetime2(0)")
                    .IsRequired();

                e.Property(x => x.DatumIsteka)
                    .HasColumnType("date");

                e.HasIndex(x => x.Kod)
                    .IsUnique();

                // RezervacijaID je UNIQUE, pa je veza 1:1.
                e.HasOne(x => x.Rezervacija)
                    .WithOne(x => x.PromoKod)
                    .HasForeignKey<PromoKod>(x => x.RezervacijaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
