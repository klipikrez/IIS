using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class Cenovnik
    {
        public int Id { get; set; }
        public int LinijaId { get; set; }

        public int KategorijaPutnikaId { get; set; }

        public int? TipPretplateId { get; set; }

        public int ValutaId { get; set; }

        public decimal Cena { get; set; }

        public DateTime DatumVazenjaOd { get; set; }

        public DateTime? DatumVazenjaDo { get; set; }

        public string Status { get; set; } = "U obradi";

        // Navigaciona svojstva
        public Linija Linija { get; set; } = null!;

        public KategorijaPutnika KategorijaPutnika { get; set; } = null!;

        public TipPretplate? TipPretplate { get; set; }

        public Valuta Valuta { get; set; } = null!;

        public ICollection<PretplatnaKarta> PretplatneKarte { get; set; } = new List<PretplatnaKarta>();

    }
}
