using System.ComponentModel.DataAnnotations.Schema;

namespace ZeleznicaAPI.Models;

public class Stanica
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Naselje { get; set; }
    public string Status { get; set; } = "U obradi";

    public ICollection<Linija> PolazneLinije { get; set; } = new List<Linija>();
    public ICollection<Linija> DolazneLinije { get; set; } = new List<Linija>();
    public ICollection<Stajaliste> Stajalista { get; set; } = new List<Stajaliste>();
}
