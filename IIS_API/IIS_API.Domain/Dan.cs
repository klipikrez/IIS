namespace IIS_API.Domain
{
    public class Dan
    {
        public long ID { get; set; }
        public DateTime Datum { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public decimal Cena { get; set; }
        public int Kapacitet { get; set; }
        public long KonferencijaID { get; set; }
        public Konferencija Konferencija { get; set; }
        public List<Predavanje> Predavanjes { get; set; } = new();
        public List<PrijavaDan> PrijavaDans { get; set; } = new();
    }
}
