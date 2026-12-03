using System.ComponentModel.DataAnnotations.Schema;

namespace ZeleznicaAPI.Models;

public class Polazak
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string Status { get; set; } = "U obradi";
    public DateTime VremePolaska { get; set; }
    public DateTime VremeDolaska { get; set; }
    public Linija Linija { get; set; } = null!;
    public int LinijaId { get; set; }

    // Vozilo i fizička mesta služe za proveru raspoloživosti sedišta.
    public string? zauzetaMesta { get; set; }

    public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
}
