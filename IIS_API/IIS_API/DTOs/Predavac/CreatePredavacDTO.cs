using FluentValidation;

namespace IIS_API.DTOs.Predavac
{
    public class CreatePredavacDTO
    {
        public string Ime { get; set; }

        public string Prezime { get; set; }
    }

    public class CreatePredavacValidator : AbstractValidator<CreatePredavacDTO>
    {
        public CreatePredavacValidator()
        {
            RuleFor(x => x.Ime)
                .NotEmpty().WithMessage("Ime je obavezno polje.")
                .MaximumLength(50).WithMessage("Ime ne sme biti duže od 50 karaktera.");

            RuleFor(x => x.Prezime)
                .NotEmpty().WithMessage("Prezime je obavezno polje.")
                .MaximumLength(50).WithMessage("Prezime ne sme biti duže od 50 karaktera.");
        }
    }

    public static class CreatePredavacDTOExtensions
    {
        public static Domain.Predavac ToPredavac(this CreatePredavacDTO dto)
        {
            return new Domain.Predavac
            {
                Ime = dto.Ime,
                Prezime = dto.Prezime
            };
        }
    }
}
