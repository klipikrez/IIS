namespace ZeleznicaAPI.Models;

public class PromocijaVaziZaLiniju
{
    public Linija Linija { get; set; } = null!;
    public int LinijaId { get; set; }
    public Promocija Promocija { get; set; } = null!;
    public int PromocijaId { get; set; }
}
