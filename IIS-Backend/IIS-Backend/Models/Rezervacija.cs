using IIS_Backend.Models;

namespace ZeleznicaAPI.Models;

public class Rezervacija
{
    public int Id { get; set; }
    public string KodRezervacije { get; set; } = string.Empty;
    public DateTime DatumKreiranja { get; set; }
    public DateTime RokVazenja { get; set; }
    public string Status { get; set; } = "U obradi";
    public string ImePutnika { get; set; } = string.Empty;
    public string PrezimePutnika { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int BrojPutnika { get; set; }

    // Nullable dok se ne poveže cenovnik člana 2.
    public decimal? UkupnaCena { get; set; }

    public int PolazakId { get; set; }
    public Polazak Polazak { get; set; } = null!;

    public Karta? Karta { get; set; }

    public PromoKod? PromoKod { get; set; }


    public ICollection<RezervisanaMesta> RezervisanaMesta { get; set; } = new List<RezervisanaMesta>();
    public ICollection<StavkaRezervacije> StavkeRezervacije { get; set; } = new List<StavkaRezervacije>();


}
