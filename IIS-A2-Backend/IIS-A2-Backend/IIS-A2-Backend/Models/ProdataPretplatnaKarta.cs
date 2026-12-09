namespace IIS_A2_Backend.Models
{
    public class ProdataPretplatnaKarta
    {
        public int Id { get; set; }

        public int PretplatnaKartaId { get; set; }

        public DateTime DatumKupovine { get; set; }

        public DateTime DatumPocetka { get; set; }

        public DateTime DatumIsteka { get; set; }

        public int LinijaId { get; set; }

        public int TipPretplateId { get; set; }

        public int KategorijaPutnikaId { get; set; }

        public int TrajanjeDana { get; set; }

        public decimal UkupnaCena { get; set; }

        public string ValutaOznaka { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime DatumEvidentiranja { get; set; }
    }
}
