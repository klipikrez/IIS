using System.ComponentModel.DataAnnotations;

namespace IIS_Backend.DTOs
{
    public class TipPretplateDTO
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Naziv tipa pretplate je obavezan.")]
        [StringLength(100)]
        public string Naziv { get; set; } = null!;

        [Range(7, 30)]
        public int TrajanjeDana { get; set; }

        public string Status { get; set; } = "U obradi";
    }
}
