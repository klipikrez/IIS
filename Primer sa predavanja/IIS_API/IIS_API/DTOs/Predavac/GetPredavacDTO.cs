
namespace IIS_API.DTOs.Predavac
{
    public class GetPredavacDTO
    {
        public long ID { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
    }

    public static class PredavacDTOExtensions
    {
        public static GetPredavacDTO ToGetPredavacDTO(this Domain.Predavac predavac)
        {
            return new GetPredavacDTO
            {
                ID = predavac.ID,
                Ime = predavac.Ime,
                Prezime = predavac.Prezime
            };
        }
    }
}
