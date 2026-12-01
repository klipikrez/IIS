using System.ComponentModel.DataAnnotations;

namespace IIS_Backend.DTOs
{
    public class VrstaLinijeDTO
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Naziv je obavezan.")]
        [StringLength(100)]
        public string Naziv { get; set; } = null!;

        [StringLength(255)]
        public string? Opis { get; set; }


 

        public string Status { get; set; } = "U obradi";
    }
}
