namespace IIS_Backend.DTOs
{
    public class KreirajPretplatnuKartuDTO
    {
        public string ImePutnika { get; set; } = string.Empty;
        public string PrezimePutnika { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public DateTime? DatumRodjenja { get; set; }

        public int LinijaId { get; set; }
        public int TipPretplateId { get; set; }
        public int KategorijaPutnikaId { get; set; }
    }

    public class PretplatnaKartaCenaDTO
    {
        public int CenovnikId { get; set; }

        public decimal OsnovnaCena { get; set; }
        public decimal ProcenatPopusta { get; set; }
        public decimal IznosPopusta { get; set; }
        public decimal Cena { get; set; }

        public string ValutaOznaka { get; set; } = string.Empty;

        public int TrajanjeDana { get; set; }
        public DateTime DatumPocetka { get; set; }
        public DateTime DatumIsteka { get; set; }
    }

    public class PretplatnaKartaDTO
    {
        public int Id { get; set; }

        public string ImePutnika { get; set; } = string.Empty;
        public string PrezimePutnika { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public DateTime DatumKupovine { get; set; }
        public DateTime DatumPocetka { get; set; }
        public DateTime DatumIsteka { get; set; }

        public decimal UkupnaCena { get; set; }
        public string ValutaOznaka { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public int LinijaId { get; set; }
        public string LinijaNaziv { get; set; } = string.Empty;
        public string VrstaLinijeNaziv { get; set; } = string.Empty;

        public int TipPretplateId { get; set; }
        public string TipPretplateNaziv { get; set; } = string.Empty;
        public int TrajanjeDana { get; set; }

        public int KategorijaPutnikaId { get; set; }
        public string KategorijaPutnikaNaziv { get; set; } = string.Empty;

        public int CenovnikId { get; set; }
    }
}