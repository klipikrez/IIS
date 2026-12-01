using System.ComponentModel.DataAnnotations.Schema;
using ZeleznicaAPI.Models;

namespace IIS_Backend.Models
{
    public class Karta
    {
        public int Id { get; set; }

      
        public int RezervacijaId { get; set; }

       
        public DateTime DatumIzdavanja { get; set; }

        
        public string QrKod { get; set; } = null!;

     
        public string Status { get; set; } = "Aktivna";

        public Rezervacija Rezervacija { get; set; } = null!;
    }
}
