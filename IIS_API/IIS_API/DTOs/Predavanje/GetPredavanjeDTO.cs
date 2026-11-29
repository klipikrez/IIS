using IIS_API.Domain;

namespace IIS_API.DTOs.Predavanje
{
    public class GetPredavanjeDTO
    {
        public long ID { get; set; }
        public string Tema { get; set; }
        public string TipPredavanja { get; set; }
        public DateTime VremePocetka { get; set; }
        public int TrajanjeUMinutima { get; set; }
        public long DanID { get; set; }
    }

    public static class GetPredavanjeDTOExtensions
    {
        public static GetPredavanjeDTO ToGetPredavanjeDTO(this Domain.Predavanje predavanje)
        {
            return new GetPredavanjeDTO
            {
                ID = predavanje.ID,
                Tema = predavanje.Tema,
                TipPredavanja = predavanje.TipPredavanja.ToString(),
                VremePocetka = predavanje.VremePocetka,
                TrajanjeUMinutima = predavanje.TrajanjeUMinutima,
                DanID = predavanje.DanID
            };
        }

    }
}
