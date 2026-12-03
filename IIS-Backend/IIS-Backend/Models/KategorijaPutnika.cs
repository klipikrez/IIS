using System.ComponentModel.DataAnnotations.Schema;

namespace IIS_Backend.Models
{
    public class KategorijaPutnika
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public int? MinimalneGodine { get; set; }

        public int? MaksimalneGodine { get; set; }

        public string Status { get; set; } = "U obradi";

        public ICollection<Cenovnik> Cenovnici { get; set; } = new List<Cenovnik>();
        public ICollection<PretplatnaKarta> PretplatneKarte { get; set; } = new List<PretplatnaKarta>();
    }
}
