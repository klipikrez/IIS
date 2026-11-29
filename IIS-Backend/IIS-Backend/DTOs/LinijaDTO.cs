using System.ComponentModel.DataAnnotations;

namespace ZeleznicaAPI.DTOs;

public class StajalisteDTO
{
    [Range(1, int.MaxValue)]
    public int StanicaId { get; set; }

    [Range(1, int.MaxValue)]
    public int Redosled { get; set; }
}

public class LinijaDTO
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Naziv { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Opis { get; set; }

    public int? RokIzmene { get; set; }
    [Range(1, int.MaxValue)]
    public int PolaznaStanicaId { get; set; }
    [Range(1, int.MaxValue)]
    public int DolaznaStanicaId { get; set; }
    [Range(1, int.MaxValue)]
    public int VrstaLinijeId { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "U obradi";

    public List<StajalisteDTO> Stajalista { get; set; } = new();
}
