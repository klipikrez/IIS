namespace IIS_Backend.DTOs
{
    public class PretplatnaKartaCreateMessage
    {
        public Guid RequestId { get; set; }

        public DateTime DatumZahteva { get; set; }

        public KreirajPretplatnuKartuDTO Podaci { get; set; } = null!;
    }
}
