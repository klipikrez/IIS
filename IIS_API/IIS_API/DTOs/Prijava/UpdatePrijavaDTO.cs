namespace IIS_API.DTOs.Prijava
{
    public class UpdatePrijavaDTO
    {
        public string Sifra { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }

        public string Email { get; set; }

        public string? Adresa { get; set; }
        public string? BrojTelefona { get; set; }

        public long ValutaID { get; set; }
        public long DrzavaID { get; set; }

        public List<long> DanIDs { get; set; } = new();
    }
}
