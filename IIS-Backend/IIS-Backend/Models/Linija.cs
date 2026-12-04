using IIS_Backend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZeleznicaAPI.Models;

public class Linija
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public int? RokIzmene { get; set; }
    public float Cena { get; set; }

    public Stanica PolaznaStanica { get; set; } = null!;
    public int PolaznaStanicaId { get; set; }

    public Stanica DolaznaStanica { get; set; } = null!;
    public int DolaznaStanicaId { get; set; }

    public VrstaLinije VrstaLinije { get; set; } = null!;
    public int VrstaLinijeId { get; set; }

    public string Status { get; set; } = "U obradi";

    public ICollection<Stajaliste> Stajalista { get; set; } = new List<Stajaliste>();
    public ICollection<Polazak> Polasci { get; set; } = new List<Polazak>();
    public ICollection<PromocijaVaziZaLiniju> Promocije { get; set; } = new List<PromocijaVaziZaLiniju>();

    public ICollection<Cenovnik> Cenovnici { get; set; } = new List<Cenovnik>();
    public ICollection<PretplatnaKarta> PretplatneKarte { get; set; } = new List<PretplatnaKarta>();
}
