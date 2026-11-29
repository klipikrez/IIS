namespace IIS_API.DTOs.Dan
{
    public class GetDanDto
    {
        public long ID { get; set; }
        public DateTime Datum { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public decimal Cena { get; set; }
        public int Kapacitet { get; set; }
    }

    public static class GetDanDTOExtensions
    {
        public static GetDanDto ToGetDanDTO(this Domain.Dan dan)
        {
            return new GetDanDto
            {
                ID = dan.ID,
                Datum = dan.Datum,
                Naziv = dan.Naziv,
                Opis = dan.Opis,
                Cena = dan.Cena,
                Kapacitet = dan.Kapacitet
            };
        }
    }
}
