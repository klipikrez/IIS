namespace IIS_API.Domain
{
    public enum StatusPromoKoda
    {
        Aktivan,
        Neaktivan,
        Iskoriscen
    }
    public class PromoKod
    {
        public long ID { get; set; }
        public string Kod { get; set; }
        public StatusPromoKoda StatusPromoKoda { get; set; }
        public Prijava KreiranPrijava { get; set; }
        public Prijava? IskoriscenPrijava { get; set; }
    }
}
