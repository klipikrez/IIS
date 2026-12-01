namespace IIS_Backend.Models
{
    public class KategorijaPutnika
    {
        public int Id { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public int? MinimalneGodine { get; set; }

        public int? MaksimalneGodine { get; set; }

        public string Status { get; set; } = "U obradi";

        public ICollection<Cenovnik> Cenovnici { get; set; } = new List<Cenovnik>();
        public ICollection<PretplatnaKarta> PretplatneKarte { get; set; } = new List<PretplatnaKarta>();
        public ICollection<StavkaRezervacije> StavkeRezervacije { get; set; } = new List<StavkaRezervacije>();
    }
}
