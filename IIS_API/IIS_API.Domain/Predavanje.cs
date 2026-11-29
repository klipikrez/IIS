namespace IIS_API.Domain
{
    public enum TipPredavanja
    {
        Otvoreno,
        Zatvoreno,
        Radionica
    }
    public class Predavanje
    {
        public long ID { get; set; }
        public string Tema { get; set; }

        public TipPredavanja TipPredavanja { get; set; }
        public DateTime VremePocetka { get; set; }

        public int TrajanjeUMinutima { get; set; }

        public long DanID { get; set; }
        public Dan Dan { get; set; }

        public List<Predavac> Predavacs { get; set; } = new();
    }
}
