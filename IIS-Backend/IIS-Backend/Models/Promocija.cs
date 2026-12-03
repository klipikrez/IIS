using System.ComponentModel.DataAnnotations.Schema;

namespace ZeleznicaAPI.Models;

public class Promocija
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public decimal ProcenatPopusta { get; set; }
    public DateTime DatumOd { get; set; }
    public DateTime DatumDo { get; set; }
    public string Status { get; set; } = "U obradi";
    public ICollection<PromocijaVaziZaLiniju> Linije { get; set; } = new List<PromocijaVaziZaLiniju>();
}
