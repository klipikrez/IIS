using System.ComponentModel.DataAnnotations;

namespace ZeleznicaAPI.DTOs;

public class KreirajRezervacijuDTO
{
    [Range(1, int.MaxValue)]
    public int PolazakId { get; set; }

    [Required, StringLength(100, MinimumLength = 2)]
    public string ImePutnika { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 2)]
    public string PrezimePutnika { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [MinLength(1)]
    public List<int> MestoIds { get; set; } = new();
}
