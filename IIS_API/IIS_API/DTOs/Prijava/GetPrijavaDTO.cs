namespace IIS_API.DTOs.Prijava
{
    public class GetPrijavaDTO
    {
        public string Sifra { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string Email { get; set; }
        public string? Adresa { get; set; }
        public string? BrojTelefona { get; set; }
        public string Valuta { get; set; }
        public string Drzava { get; set; }
        public string KreiranPromoKod { get; set; }
        public string? IskoriscenPromoKod { get; set; }
        public decimal UkupnaCena { get; set; }
        public List<DanForGetPrijavaDTO> Dans { get; set; } = new();
    }

    public class DanForGetPrijavaDTO
    {
        public long ID { get; set; }
        public DateTime Datum { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
    }

    public static class GetPrijavaDTOExtensions
    {
        public static GetPrijavaDTO ToGetPrijavaDTO(this Domain.Prijava prijava)
        {
            return new GetPrijavaDTO
            {
                Sifra = prijava.Sifra,
                Ime = prijava.Ime,
                Prezime = prijava.Prezime,
                Email = prijava.Email,
                Adresa = prijava.Adresa,
                BrojTelefona = prijava.BrojTelefona,
                Valuta = prijava.Valuta.Naziv,
                Drzava = prijava.Drzava.Naziv,
                KreiranPromoKod = prijava.KreiranPromoKod.Kod,
                IskoriscenPromoKod = prijava.IskoriscenPromoKod?.Kod,
                UkupnaCena = prijava.UkupnaCena,
                Dans = prijava.PrijavaDans
                    .Select(pd => pd.Dan.ToDanForGetPrijavaDTO())
                    .ToList()
            };
        }

        public static DanForGetPrijavaDTO ToDanForGetPrijavaDTO(this Domain.Dan dan)
        {
            return new DanForGetPrijavaDTO
            {
                ID = dan.ID,
                Datum = dan.Datum,
                Naziv = dan.Naziv,
                Opis = dan.Opis
            };
        }
    }
}
