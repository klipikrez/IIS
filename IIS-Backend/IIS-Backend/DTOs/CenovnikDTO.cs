using System.ComponentModel.DataAnnotations;

namespace IIS_Backend.DTOs
{
    public class CenovnikDTO
    {
        public int Id { get; set; }

       
        public int LinijaId { get; set; }

       
        public int KategorijaPutnikaId { get; set; }

        public int? TipPretplateId { get; set; }

        
        public int ValutaId { get; set; }


        [Range(typeof(decimal), "0", "9999999999.99",
     ErrorMessage = "Cena ne može biti negativna.")]

        public decimal Cena { get; set; }

        [Required]
        public DateTime DatumVazenjaOd { get; set; }

        public DateTime? DatumVazenjaDo { get; set; }

        public string Status { get; set; } = "U obradi";
    }
}
