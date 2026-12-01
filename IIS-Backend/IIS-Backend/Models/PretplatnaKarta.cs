using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class PretplatnaKarta
    {
        public int Id { get; set; }

       
        public string BrojKarte { get; set; } = string.Empty;

       
        public int PutnikId { get; set; }
        public int LinijaId { get; set; }

        
        public int TipPretplateId { get; set; }

      
        public int KategorijaPutnikaId { get; set; }

        public int CenovnikId { get; set; }

      
        public DateTime DatumKupovine { get; set; }

       
        public DateTime DatumPocetka { get; set; }

       
        public DateTime DatumIsteka { get; set; }

       
        public decimal UkupnaCena { get; set; }

       
        public string Status { get; set; } = "Aktivna";

        // Navigaciona svojstva
        public Putnik Putnik { get; set; } = null!;

        public Linija Linija { get; set; } = null!;

        public TipPretplate TipPretplate { get; set; } = null!;

        public KategorijaPutnika KategorijaPutnika { get; set; } = null!;

        public Cenovnik Cenovnik { get; set; } = null!;
    }
}
