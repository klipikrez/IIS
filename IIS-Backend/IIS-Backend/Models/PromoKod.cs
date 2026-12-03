using System.ComponentModel.DataAnnotations.Schema;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class PromoKod
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string Kod { get; set; } = null!;

        public decimal ProcenatPopusta { get; set; }

        public DateTime DatumKreiranja { get; set; }

        public DateTime? DatumIsteka { get; set; }

        public string Status { get; set; } = null!;

        public Rezervacija Rezervacija { get; set; } = null!;
        public int RezervacijaId { get; set; }
    }
}
