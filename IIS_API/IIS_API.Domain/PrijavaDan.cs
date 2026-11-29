namespace IIS_API.Domain
{
    public class PrijavaDan
    {
        public long ID { get; set; }
        public long PrijavaID { get; set; }
        public Prijava Prijava { get; set; }
        public long DanID { get; set; }
        public Dan Dan { get; set; }
    }
}
