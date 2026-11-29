using System.ComponentModel.DataAnnotations;

namespace ZeleznicaAPI.DTOs;

public class PromocijaDTO
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Naziv { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Opis { get; set; }

    [Range(typeof(decimal), "0.01", "100.00")]
    public decimal ProcenatPopusta { get; set; }

    public DateTime DatumOd { get; set; }
    public DateTime DatumDo { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "U obradi";

    public List<int> LinijaIds { get; set; } = new();
}
