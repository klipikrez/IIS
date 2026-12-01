namespace ZeleznicaAPI.Models;

// Fizička kategorija sedišta u vozilu; nije šifarnik člana 2.
public class TipMesta
{
    public int Id { get; set; }
    public string Naziv { get; set; } = string.Empty;
    public ICollection<Mesto> Mesta { get; set; } = new List<Mesto>();
}
