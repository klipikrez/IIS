namespace ZeleznicaAPI.Models;

public class Vozilo
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public ICollection<Mesto> Mesta { get; set; } = new List<Mesto>();
    public ICollection<Polazak> Polasci { get; set; } = new List<Polazak>();
}
