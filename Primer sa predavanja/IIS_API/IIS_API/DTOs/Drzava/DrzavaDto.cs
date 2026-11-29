namespace IIS_API.DTOs.Drzava
{
    public class DrzavaDto
    {
        public long ID { get; set; }
        public string Naziv { get; set; }
    }

    public static class DrzavaDtoExtensions
    {
        public static DrzavaDto ToDto(this Domain.Drzava drzava)
        {
            return new DrzavaDto
            {
                ID = drzava.ID,
                Naziv = drzava.Naziv
            };
        }
    }
}
