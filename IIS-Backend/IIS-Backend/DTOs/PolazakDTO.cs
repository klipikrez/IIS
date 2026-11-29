using System.ComponentModel.DataAnnotations;

namespace ZeleznicaAPI.DTOs;

public class PolazakDTO
{
    public int Id { get; set; }
    [Required, MaxLength(20)]
    public string Status { get; set; } = "U obradi";
    public DateTime VremePolaska { get; set; }
    public DateTime VremeDolaska { get; set; }
    [Range(1, int.MaxValue)]
    public int LinijaId { get; set; }
}
