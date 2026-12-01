using System.ComponentModel.DataAnnotations;

namespace IIS_Backend.DTOs
{
    public class KategorijaPutnikaDTO
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Naziv kategorije je obavezan.")]
        [StringLength(100)]
        public string Naziv { get; set; } = null!;

        [Range(0, int.MaxValue)]
        public int? MinimalneGodine { get; set; }

        [Range(0, int.MaxValue)]
        public int? MaksimalneGodine { get; set; }

        public string Status { get; set; } = "U obradi";
    }
}
