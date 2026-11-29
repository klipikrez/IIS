namespace IIS_API.Domain
{
    // Kada se prijava kreira asinhrono (preko reda), klijent vise ne dobija gresku u HTTP odgovoru.
    // Zato svaku gresku pri obradi zahteva upisujemo u ovu tabelu, a klijent je kasnije
    // dohvata preko email + sifra (GET api/prijava/error).
    public class PrijavaCreationRequestError
    {
        public long ID { get; set; }
        public DateTime DatumKreiranja { get; set; }
        public string Sifra { get; set; }
        public string Email { get; set; }
        public string ErrorMessage { get; set; }
    }
}
