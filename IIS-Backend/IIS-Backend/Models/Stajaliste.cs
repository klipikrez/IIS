namespace ZeleznicaAPI.Models;

public class Stajaliste
{
    public Linija Linija { get; set; } = null!;
    public int LinijaId { get; set; }
    public Stanica Stanica { get; set; } = null!;
    public int StanicaId { get; set; }
    public int Redosled { get; set; }
}
