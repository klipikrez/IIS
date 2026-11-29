namespace IIS_API.Domain
{
    public class Predavac
    {
        public long ID { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public List<Predavanje> Predavanjes { get; set; } = new();
    }
}
