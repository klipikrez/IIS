using FluentValidation;

namespace IIS_API.DTOs.Prijava
{
    public class PonistiPrijavuDTO
    {
        public string Email { get; set; }
        public string Sifra { get; set; }
    }

    public class PonistiPrijavuValidator : AbstractValidator<PonistiPrijavuDTO>
    {
        public PonistiPrijavuValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email je obavezno polje.")
                .EmailAddress().WithMessage("Email nije u ispravnom formatu.");

            RuleFor(x => x.Sifra)
                .NotEmpty().WithMessage("Šifra je obavezno polje.");
        }
    }
}
