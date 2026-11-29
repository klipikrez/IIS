using FluentValidation;

namespace IIS_API.DTOs.Prijava
{
    public class CreatePrijavaDTO
    {
        public string Ime { get; set; }
        public string Prezime { get; set; }

        public string Email { get; set; }

        public string? Adresa { get; set; }
        public string? BrojTelefona { get; set; }

        public long ValutaID { get; set; }
        public long DrzavaID { get; set; }

        public string? PromoKod { get; set; }
        public List<long> DanIDs { get; set; } = new();
    }

    public class CreatePrijavaDTOValidator : AbstractValidator<CreatePrijavaDTO>
    {
        public CreatePrijavaDTOValidator()
        {
            RuleFor(x => x.Ime)
                .NotEmpty().WithMessage("Ime je obavezno polje.")
                .MaximumLength(50).WithMessage("Ime ne sme biti duže od 50 karaktera.");

            RuleFor(x => x.Prezime)
                .NotEmpty().WithMessage("Prezime je obavezno polje.")
                .MaximumLength(50).WithMessage("Prezime ne sme biti duže od 50 karaktera.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email je obavezno polje.")
                .EmailAddress().WithMessage("Email nije u ispravnom formatu.");

            RuleFor(x => x.BrojTelefona)
                .MaximumLength(20).WithMessage("Broj telefona ne sme biti duži od 20 karaktera.");

            RuleFor(x => x.ValutaID)
                .GreaterThan(0).WithMessage("Valuta mora biti izabrana.");

            RuleFor(x => x.DrzavaID)
                .GreaterThan(0).WithMessage("Država mora biti izabrana.");

            RuleFor(x => x.DanIDs)
                .NotEmpty().WithMessage("Mora biti izabran bar jedan dan.")
                .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("Isti dan ne sme biti izabran više puta.");
        }
    }

}
