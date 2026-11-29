namespace IIS_API.Domain.Events
{
    // "Omotac" za sve dogadjaje vezane za prijavu koji se salju na message broker (Redis kanal prijava_events).
    // EventType govori sta se desilo, a Data sadrzi serijalizovan (JSON) payload konkretnog dogadjaja.
    // Na osnovu EventType-a, drugi api -> API_Portal zna koji tip dogadjaja je u pitanju i sta treba dalje da radi sa Data poljem.
    public class PrijavaEvent
    {
        public const string ChannelName = "prijava_events";

        public const string PrijavaCreatedEventType = "PrijavaCreated";
        public const string PrijavaCancelledEventType = "PrijavaCancelled";

        public string EventType { get; set; }
        public DateTime EventDate { get; set; }
        public string Data { get; set; }
    }

    public class PrijavaCreatedEventData
    {
        public long PrijavaID { get; set; }
        public string Drzava { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class PrijavaCancelledEventData
    {
        public long PrijavaID { get; set; }
        public string Drzava { get; set; }
        public DateTime CancelledAt { get; set; }
    }
}
