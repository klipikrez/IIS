using System.ComponentModel.DataAnnotations.Schema;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class PretplatnaKarta
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }


        public DateTime DatumKupovine { get; set; }


        public DateTime DatumPocetka { get; set; }


        public DateTime DatumIsteka { get; set; }


        public decimal UkupnaCena { get; set; }


        public string Status { get; set; } = "Aktivna";
        //na osnovu emaila vezujemo pretplatnu kartu za korisnika koji je kupio pretplatnu kartu
        public string ImePutnika { get; set; } = string.Empty;
        public string PrezimePutnika { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public DateTime? DatumRodjenja { get; set; }
        public Linija Linija { get; set; } = null!;
        public int LinijaId { get; set; }

        public TipPretplate TipPretplate { get; set; } = null!;
        public int TipPretplateId { get; set; }

        public KategorijaPutnika KategorijaPutnika { get; set; } = null!;
        public int KategorijaPutnikaId { get; set; }
        public Cenovnik Cenovnik { get; set; } = null!;
        public int CenovnikId { get; set; }
    }
}
