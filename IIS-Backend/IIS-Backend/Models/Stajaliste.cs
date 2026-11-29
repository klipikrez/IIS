namespace ZeleznicaAPI.Models;

public class Stajaliste
{
    public int LinijaId { get; set; }
    public Linija Linija { get; set; } = null!;
    public int StanicaId { get; set; }
    public Stanica Stanica { get; set; } = null!;
    public int Redosled { get; set; }
}
