namespace IIS_API.DTOs.Konferencija
{
    public class KonferencijaBasicInfoDto
    {
        public long ID { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public string Lokacija { get; set; }
        public List<DanKonferencijeBasicInfoDto> Dani { get; set; } = new();
    }

    public class DanKonferencijeBasicInfoDto
    {
        public long ID { get; set; }
        public DateTime Datum { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public decimal Cena { get; set; }
        public int Kapacitet { get; set; }

        public List<PredavanjeForKonferencijaBasicInfoDto> Predavanja { get; set; } = new();
    }

    public class PredavanjeForKonferencijaBasicInfoDto
    {
        public long ID { get; set; }
        public string Tema { get; set; }
        public string TipPredavanja { get; set; }
        public DateTime VremePocetka { get; set; }
        public int TrajanjeUMinutima { get; set; }

        public List<PredavacForKonferencijaBasicInfoDto> Predavaci { get; set; } = new();
    }

    public class PredavacForKonferencijaBasicInfoDto
    {
        public long ID { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
    }

    public static class KonferencijaBasicInfoDtoExtensions
    {
        public static KonferencijaBasicInfoDto ToKonferencijaBasicInfoDto(this Domain.Konferencija konferencija)
        {
            return new KonferencijaBasicInfoDto()
            {
                ID = konferencija.ID,
                Naziv = konferencija.Naziv,
                Opis = konferencija.Opis,
                Lokacija = konferencija.Lokacija,
                Dani = konferencija.Dans
                    .Select(dan => dan.ToDanKonferencijeBasicInfoDto())
                    .ToList()
            };
        }

        public static DanKonferencijeBasicInfoDto ToDanKonferencijeBasicInfoDto(this Domain.Dan dan)
        {
            return new DanKonferencijeBasicInfoDto()
            {
                ID = dan.ID,
                Datum = dan.Datum,
                Naziv = dan.Naziv,
                Opis = dan.Opis,
                Cena = dan.Cena,
                Kapacitet = dan.Kapacitet,
                Predavanja = dan.Predavanjes
                    .Select(predavanje => predavanje.ToPredavanjeForKonferencijaBasicInfoDto())
                    .ToList()
            };
        }

        public static PredavanjeForKonferencijaBasicInfoDto ToPredavanjeForKonferencijaBasicInfoDto(this Domain.Predavanje predavanje)
        {
            return new PredavanjeForKonferencijaBasicInfoDto()
            {
                ID = predavanje.ID,
                Tema = predavanje.Tema,
                TipPredavanja = predavanje.TipPredavanja.ToString(),
                VremePocetka = predavanje.VremePocetka,
                TrajanjeUMinutima = predavanje.TrajanjeUMinutima,
                Predavaci = predavanje.Predavacs
                    .Select(predavac => predavac.ToPredavacForKonferencijaBasicInfoDto())
                    .ToList()
            };
        }

        public static PredavacForKonferencijaBasicInfoDto ToPredavacForKonferencijaBasicInfoDto(this Domain.Predavac predavac)
        {
            return new PredavacForKonferencijaBasicInfoDto()
            {
                ID = predavac.ID,
                Ime = predavac.Ime,
                Prezime = predavac.Prezime
            };
        }
    }
}
