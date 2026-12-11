namespace IIS_API.Domain.Events
{
    // "Omotac" za sve dogadjaje vezane za prijavu koji se salju na message broker (Redis kanal prijava_events).
    // EventType govori sta se desilo, a Data sadrzi serijalizovan (JSON) payload konkretnog dogadjaja.
    // Na osnovu EventType-a, drugi api -> API_Portal zna koji tip dogadjaja je u pitanju i sta treba dalje da radi sa Data poljem.
    public class RezervacijaEvent
    {
        public const string ChannelName = "rezervacija_events";

        public const string RezervacijaCreatedEventType = "RezervacijaCreated";
        public const string RezervacijaCancelledEventType = "RezervacijaCancelled";

        public string EventType { get; set; }
        public DateTime EventDate { get; set; }
        public string Data { get; set; }
    }

    public class RezervacijaCreatedEventData
    {
        public int RezervacijaId { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string EmailPutnika { get; set; }
        public decimal? UkupnaCena { get; set; }
        public string Status { get; set; } = string.Empty;
        public int PolazakId { get; set; }
    }

    public class RezervacijaCancelledEventData
    {
        public long RezervacijaID { get; set; }
        public string ImePutnika { get; set; }
        public DateTime CancelledAt { get; set; }
    }
}
