namespace IIS_API.DTOs.Prijava
{
    public class PrijavaCreationErrorDto
    {
        public long ID { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string Sifra { get; set; }
        public string Email { get; set; }
        public string ErrorMessage { get; set; }
    }

    public static class PrijavaCreationErrorDtoMapper
    {
        public static PrijavaCreationErrorDto ToDto(this Domain.PrijavaCreationRequestError error)
        {
            return new PrijavaCreationErrorDto
            {
                ID = error.ID,
                DatumKreiranja = error.DatumKreiranja,
                Sifra = error.Sifra,
                Email = error.Email,
                ErrorMessage = error.ErrorMessage
            };
        }
    }
}
