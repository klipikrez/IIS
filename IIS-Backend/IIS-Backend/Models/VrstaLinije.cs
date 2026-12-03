using System.ComponentModel.DataAnnotations.Schema;

namespace ZeleznicaAPI.Models;

public class VrstaLinije
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public string Status { get; set; } = "U obradi";
    public ICollection<Linija> Linije { get; set; } = new List<Linija>();
}
