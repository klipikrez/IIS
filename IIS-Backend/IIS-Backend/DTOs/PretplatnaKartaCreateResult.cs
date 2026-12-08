namespace IIS_Backend.DTOs
{
    public class PretplatnaKartaCreateResult
    {
        public Guid RequestId { get; set; }

        public bool Success { get; set; }

        public int StatusCode { get; set; }

        public string? Message { get; set; }

        public PretplatnaKartaDTO? Karta { get; set; }
    }
}
