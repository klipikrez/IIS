namespace ZeleznicaAPI.Models;

public class Mesto
{
    public int Id { get; set; }
    public string Oznaka { get; set; } = string.Empty;
    public bool Zauzeto { get; set; }
    public int Kapacitet { get; set; } = 1;

    public int VoziloId { get; set; }
    public Vozilo Vozilo { get; set; } = null!;

    public int TipMestaId { get; set; }
    public TipMesta TipMesta { get; set; } = null!;

    public ICollection<RezervisanaMesta> Rezervacije { get; set; } = new List<RezervisanaMesta>();
}
