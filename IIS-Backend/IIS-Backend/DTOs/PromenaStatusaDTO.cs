using System.ComponentModel.DataAnnotations;

namespace IIS_Backend.DTOs
{
    public class PromenaStatusaDTO
    {
        [Required(ErrorMessage = "Status je obavezan.")]
        public string Status { get; set; } = null!;
    }
}
