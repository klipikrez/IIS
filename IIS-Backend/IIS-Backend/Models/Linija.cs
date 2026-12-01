using IIS_Backend.Models;

namespace ZeleznicaAPI.Models;

public class Linija
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public string? Opis { get; set; }
    public int? RokIzmene { get; set; }

    public int PolaznaStanicaId { get; set; }
    public Stanica PolaznaStanica { get; set; } = null!;

    public int DolaznaStanicaId { get; set; }
    public Stanica DolaznaStanica { get; set; } = null!;

    public int VrstaLinijeId { get; set; }
    public VrstaLinije VrstaLinije { get; set; } = null!;

    public string Status { get; set; } = "U obradi";

    public ICollection<Stajaliste> Stajalista { get; set; } = new List<Stajaliste>();
    public ICollection<Polazak> Polasci { get; set; } = new List<Polazak>();
    public ICollection<PromocijaVaziZaLiniju> Promocije { get; set; } = new List<PromocijaVaziZaLiniju>();

    public ICollection<Cenovnik> Cenovnici { get; set; } = new List<Cenovnik>();
    public ICollection<PretplatnaKarta> PretplatneKarte { get; set; } = new List<PretplatnaKarta>();
}
