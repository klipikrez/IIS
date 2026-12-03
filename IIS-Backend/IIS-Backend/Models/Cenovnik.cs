using System.ComponentModel.DataAnnotations.Schema;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class Cenovnik
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public decimal Cena { get; set; }

        public DateTime DatumVazenjaOd { get; set; }

        public DateTime? DatumVazenjaDo { get; set; }

        public string Status { get; set; } = "U obradi";

        // Navigaciona svojstva
        public Linija Linija { get; set; } = null!;
        public int LinijaId { get; set; }

        public KategorijaPutnika KategorijaPutnika { get; set; } = null!;
        public int KategorijaPutnikaId { get; set; }

        public TipPretplate? TipPretplate { get; set; }
        public int? TipPretplateId { get; set; }

        public Valuta Valuta { get; set; } = null!;
        public int ValutaId { get; set; }

        public ICollection<PretplatnaKarta> PretplatneKarte { get; set; } = new List<PretplatnaKarta>();

    }
}
