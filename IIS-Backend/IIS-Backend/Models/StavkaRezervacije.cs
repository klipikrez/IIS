using System.ComponentModel.DataAnnotations.Schema;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class StavkaRezervacije
    {
        public int Id { get; set; }

       
        public int RezervacijaId { get; set; }


        public int KategorijaPutnikaId { get; set; }

       
        public int BrojPutnika { get; set; }

        
        public decimal JedinicnaCena { get; set; }

        // Navigaciona svojstva
        public Rezervacija Rezervacija { get; set; } = null!;

        public KategorijaPutnika KategorijaPutnika { get; set; } = null!;
    }
}
