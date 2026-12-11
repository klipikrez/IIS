namespace IIS_A2_Backend.Models
{
    // Read model u A2 bazi; nije originalni domen model iz ZeleznicaAPI.
    public class KreiranaRezervacija
    {
        public int Id { get; set; }

        // ID rezervacije iz glavnog sistema.
        public int RezervacijaId { get; set; }

        public DateTime DatumKreiranja { get; set; }
        public string EmailPutnika { get; set; }
        public decimal? UkupnaCena { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PolazakId { get; set; }

        public DateTime DatumEvidentiranja { get; set; }
    }
}
