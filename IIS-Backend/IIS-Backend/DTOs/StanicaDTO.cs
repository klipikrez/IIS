using System.ComponentModel.DataAnnotations;

namespace ZeleznicaAPI.DTOs;

public class StanicaDTO
{
    public int Id { get; set; }

    [Required, StringLength(150, MinimumLength = 2)]
    public string Naziv { get; set; } = string.Empty;

    [StringLength(150)]
    public string? Naselje { get; set; }

    [Required]
    public string Status { get; set; } = "U obradi";
}
