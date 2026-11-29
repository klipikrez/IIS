namespace IIS_API.DTOs.Prijava
{
    // Odgovor na POST api/prijava/Create.
    // Klijent NE dobija kreiranu prijavu (ona jos ne postoji), vec samo email + sifru
    // sa kojima kasnije proverava status:
    //   GET api/prijava?email=..&sifra=..        -> prijava je kreirana
    //   GET api/prijava/error?email=..&sifra=..  -> obrada nije uspela i zasto
    public class CreatePrijavaResponseMessage
    {
        public string Sifra { get; set; }
        public string Email { get; set; }
    }
}
