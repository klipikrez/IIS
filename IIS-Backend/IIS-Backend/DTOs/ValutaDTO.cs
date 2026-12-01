using System.ComponentModel.DataAnnotations;

namespace IIS_Backend.DTOs
{
    public class ValutaDTO
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Naziv valute je obavezan.")]
        [StringLength(100)]
        public string Naziv { get; set; } = null!;

        [Required(ErrorMessage = "Oznaka valute je obavezna.")]
        [StringLength(3, MinimumLength = 3)]
        public string Oznaka { get; set; } = null!;

        public string Status { get; set; } = "U obradi";
    }
}
