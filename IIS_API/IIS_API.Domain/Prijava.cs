namespace IIS_API.Domain
{
    public class Prijava
    {
        public long ID { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public bool JeAktivna { get; set; }
        public string Sifra { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }

        public string Email { get; set; }

        public string? Adresa { get; set; }
        public string? BrojTelefona { get; set; }

        public decimal UkupnaCena { get; set; }

        public long ValutaID { get; set; }
        public Valuta Valuta { get; set; }

        public long DrzavaID { get; set; }
        public Drzava Drzava { get; set; }

        public long KreiranPromoKodID { get; set; }
        public PromoKod KreiranPromoKod { get; set; }

        public long? IskoriscenPromoKodID { get; set; }
        public PromoKod? IskoriscenPromoKod { get; set; }

        public List<PrijavaDan> PrijavaDans { get; set; } = new();

    }
}
