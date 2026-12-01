namespace ZeleznicaAPI.Models;

public class RezervisanaMesta
{
    public int Id { get; set; }
    public int RezervacijaId { get; set; }
    public Rezervacija Rezervacija { get; set; } = null!;
    public int MestoId { get; set; }
    public Mesto Mesto { get; set; } = null!;
    public int Kolicina { get; set; } = 1;
}
