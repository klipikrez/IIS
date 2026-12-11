namespace IIS_A2_Backend.Events
{
    public class RezervacijaEvent
    {
        public const string StreamName = "rezervacija_events";
        public const string RezervacijaCreatedEventType = "RezervacijaCreated";

        public string EventType { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Data { get; set; } = string.Empty;
    }

    // Payload koji glavni backend treba da objavi u Redis Stream-u.
    public class RezervacijaCreatedEventData
    {
        public int RezervacijaId { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string EmailPutnika { get; set; }
        public decimal? UkupnaCena { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PolazakId { get; set; }
    }
}
