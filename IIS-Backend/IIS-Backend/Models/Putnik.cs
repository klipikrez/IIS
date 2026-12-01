using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class Putnik
    {
        public int Id { get; set; }

        public string Ime { get; set; } = string.Empty;

        public string Prezime { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateTime DatumRodjenja { get; set; }

        public bool EmailPotvrdjen { get; set; }

        public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
        public ICollection<PretplatnaKarta> PretplatneKarte { get; set; } = new List<PretplatnaKarta>();
    }
}
