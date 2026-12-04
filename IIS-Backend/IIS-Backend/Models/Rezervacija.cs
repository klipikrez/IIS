using IIS_Backend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace ZeleznicaAPI.Models;

public class Rezervacija
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public string KodRezervacije { get; set; } = string.Empty;
    public DateTime DatumKreiranja { get; set; }
    // public DateTime RokVazenja { get; set; }
    public string Status { get; set; } = "U obradi";
    public string ImePutnika { get; set; } = string.Empty;
    public string PrezimePutnika { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int BrojPutnika { get; set; }

    public decimal? UkupnaCena { get; set; }
    public decimal? CenaPoOsobi { get; set; }
    public decimal ProcenatPopusta { get; set; }

    public int PolazakId { get; set; }
    public Polazak Polazak { get; set; } = null!;
    public int CenovnikId { get; set; }
    public PromoKod? PromoKod { get; set; }
    public int? PromoKodId { get; set; }
    public Promocija? Promocija { get; set; }
    public int? PromocijaId { get; set; }

    public string RezervisanaMesta { get; set; }


}
