namespace IIS_Backend.DTOs
{
    public class ExchangeRateDto
    {
        public string Base { get; set; }
        public string Quote { get; set; }
        public decimal Rate { get; set; }
        public DateTime Date { get; set; }
    }
}
