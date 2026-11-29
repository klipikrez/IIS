using System.ComponentModel.DataAnnotations;

namespace ZeleznicaAPI.DTOs;

public class StanicaDTO
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Naziv { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? Naselje { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "U obradi";
}
