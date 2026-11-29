namespace IIS_API.Domain
{
    public class Konferencija
    {
        public long ID { get; set; }
        public string Naziv { get; set; }
        public string Lokacija { get; set; }
        public string Opis { get; set; }
        public List<Dan> Dans { get; set; } = new();
    }
}
