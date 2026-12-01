namespace ZeleznicaAPI.Models;

public class Polazak
{
    public int Id { get; set; }
    public string Status { get; set; } = "U obradi";
    public DateTime VremePolaska { get; set; }
    public DateTime VremeDolaska { get; set; }
    public int LinijaId { get; set; }
    public Linija Linija { get; set; } = null!;

    // Vozilo i fizička mesta služe za proveru raspoloživosti sedišta.
    public int? VoziloId { get; set; }
    public Vozilo? Vozilo { get; set; }

    public ICollection<Rezervacija> Rezervacije { get; set; } = new List<Rezervacija>();
}
