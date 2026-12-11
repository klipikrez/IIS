using ZeleznicaAPI.DTOs;

namespace IIS_Backend.DTOs;

public class RezervacijaCreateMessage
{
    public string KodRezervacije { get; set; } = string.Empty;
    public KreirajRezervacijuDTO Podaci { get; set; } = null!;
}
