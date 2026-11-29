using IIS_API.Domain;

namespace IIS_API.DTOs.Predavanje
{
    public class GetPredavanjeDetailsDTO
    {
        public string Tema { get; set; }
        public string TipPredavanja { get; set; }
        public DateTime VremePocetka { get; set; }
        public int TrajanjeUMinutima { get; set; }
        public DanForGetPredavanjeDetailsDTO Dan { get; set; }
        public List<PredavacForGetPredavanjeDetailsDTO> Predavacs { get; set; } = new();
    }

    public class DanForGetPredavanjeDetailsDTO
    {
        public long ID { get; set; }
        public DateTime Datum { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public decimal Cena { get; set; }
        public int Kapacitet { get; set; }
    }

    public class PredavacForGetPredavanjeDetailsDTO
    {
        public long ID { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
    }

    public static class GetPredavanjeDetailsDTOExtensions
    {
        public static GetPredavanjeDetailsDTO ToGetPredavanjeDetailsDTO(this Domain.Predavanje predavanje)
        {
            return new GetPredavanjeDetailsDTO
            {
                Tema = predavanje.Tema,
                TipPredavanja = predavanje.TipPredavanja.ToString(),
                VremePocetka = predavanje.VremePocetka,
                TrajanjeUMinutima = predavanje.TrajanjeUMinutima,
                Dan = predavanje.Dan.ToDanForGetPredavanjeDetailsDTO(),
                Predavacs = predavanje.Predavacs
                    .Select(p => p.ToPredavacForGetPredavanjeDetailsDTO())
                    .ToList()
            };
        }

        public static DanForGetPredavanjeDetailsDTO ToDanForGetPredavanjeDetailsDTO(this Domain.Dan dan)
        {
            return new DanForGetPredavanjeDetailsDTO
            {
                ID = dan.ID,
                Datum = dan.Datum,
                Naziv = dan.Naziv,
                Opis = dan.Opis,
                Cena = dan.Cena,
                Kapacitet = dan.Kapacitet
            };
        }

        public static PredavacForGetPredavanjeDetailsDTO ToPredavacForGetPredavanjeDetailsDTO(this Domain.Predavac predavac)
        {
            return new PredavacForGetPredavanjeDetailsDTO
            {
                ID = predavac.ID,
                Ime = predavac.Ime,
                Prezime = predavac.Prezime
            };
        }

    }
}
