namespace IIS_API.DTOs.Valuta
{
    public class ValutaDto
    {
        public long ID { get; set; }
        public string Kod { get; set; }
        public string Naziv { get; set; }
    }

    public static class ValutaDtoExtensions
    {
        public static ValutaDto ToDto(this Domain.Valuta valuta)
        {
            return new ValutaDto
            {
                ID = valuta.ID,
                Kod = valuta.Kod,
                Naziv = valuta.Naziv
            };
        }
    }
}
