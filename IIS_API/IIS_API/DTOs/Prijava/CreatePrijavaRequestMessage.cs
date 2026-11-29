namespace IIS_API.DTOs.Prijava
{
    public class CreatePrijavaRequestMessage
    {
        public string Sifra { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }

        public string Email { get; set; }

        public string? Adresa { get; set; }
        public string? BrojTelefona { get; set; }

        public long ValutaID { get; set; }
        public long DrzavaID { get; set; }

        public string? PromoKod { get; set; }
        public List<long> DanIDs { get; set; } = new();
    }

    public static class CreatePrijavaRequestMessageExtensions
    {
        public static CreatePrijavaRequestMessage ToCreatePrijavaRequestMessage(this CreatePrijavaDTO dto, string sifra)
        {
            return new CreatePrijavaRequestMessage
            {
                Sifra = sifra,
                Ime = dto.Ime,
                Prezime = dto.Prezime,
                Email = dto.Email,
                Adresa = dto.Adresa,
                BrojTelefona = dto.BrojTelefona,
                ValutaID = dto.ValutaID,
                DrzavaID = dto.DrzavaID,
                PromoKod = dto.PromoKod,
                DanIDs = dto.DanIDs
            };
        }

        public static Domain.Prijava ToPrijava(this CreatePrijavaRequestMessage request)
        {
            return new Domain.Prijava
            {
                Sifra = request.Sifra,
                Ime = request.Ime,
                Prezime = request.Prezime,
                Email = request.Email,
                Adresa = request.Adresa,
                BrojTelefona = request.BrojTelefona,
                ValutaID = request.ValutaID,
                DrzavaID = request.DrzavaID,
            };
        }
    }
}
