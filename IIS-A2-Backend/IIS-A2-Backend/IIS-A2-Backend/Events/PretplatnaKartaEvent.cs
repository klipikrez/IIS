namespace IIS_A2_Backend.Events
{
    public class PretplatnaKartaEvent
    {
        public const string StreamName =
            "pretplatna_karta_events";

        public const string PretplatnaKartaCreatedEventType =
            "PretplatnaKartaCreated";

        public const string PretplatnaKartaUpdatedEventType =
            "PretplatnaKartaUpdated";

        public const string PretplatnaKartaCancelledEventType =
            "PretplatnaKartaCancelled";

        public string EventType { get; set; } = string.Empty;

        public DateTime EventDate { get; set; }

        public string Data { get; set; } = string.Empty;
    }

    public class PretplatnaKartaCreatedEventData
    {
        public int PretplatnaKartaId { get; set; }

        public DateTime DatumKupovine { get; set; }

        public DateTime DatumPocetka { get; set; }

        public DateTime DatumIsteka { get; set; }

        public int LinijaId { get; set; }

        public int TipPretplateId { get; set; }

        public int KategorijaPutnikaId { get; set; }

        public int TrajanjeDana { get; set; }

        public decimal UkupnaCena { get; set; }

        public string ValutaOznaka { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
    }
}
