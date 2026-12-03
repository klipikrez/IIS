using System.ComponentModel.DataAnnotations.Schema;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class Valuta
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Naziv { get; set; } = string.Empty;

        public string Oznaka { get; set; } = string.Empty;

        public string Status { get; set; } = "U obradi";

        public ICollection<Cenovnik> Cenovnici { get; set; } = new List<Cenovnik>();
        public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
    }
}
