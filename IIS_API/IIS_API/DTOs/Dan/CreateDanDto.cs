using FluentValidation;

namespace IIS_API.DTOs.Dan
{
    public class CreateDanDto
    {
        public DateTime Datum { get; set; }
        public string Naziv { get; set; }
        public string Opis { get; set; }
        public decimal Cena { get; set; }
        public int Kapacitet { get; set; }
    }

    public class CreateDanValidator : AbstractValidator<CreateDanDto>
    {
        public CreateDanValidator()
        {
            RuleFor(x => x.Datum)
                .GreaterThan(_ => DateTime.Now).WithMessage("Datum dana mora biti u budućnosti.");

            RuleFor(x => x.Naziv)
                .NotEmpty().WithMessage("Naziv je obavezno polje.")
                .MaximumLength(100).WithMessage("Naziv ne sme biti duži od 100 karaktera.");

            RuleFor(x => x.Opis)
                .NotEmpty().WithMessage("Opis je obavezno polje.");

            RuleFor(x => x.Cena)
                .GreaterThanOrEqualTo(0).WithMessage("Cena ne sme biti negativna.");

            RuleFor(x => x.Kapacitet)
                .GreaterThan(0).WithMessage("Kapacitet mora biti veći od 0.");
        }
    }

    public static class CreateDanDTOExtensions
    {
        public static CreateDanDto ToCreateDanDTO(this Domain.Dan dan)
        {
            return new CreateDanDto
            {
                Datum = dan.Datum,
                Naziv = dan.Naziv,
                Opis = dan.Opis,
                Cena = dan.Cena,
                Kapacitet = dan.Kapacitet
            };
        }

        public static Domain.Dan ToDan(this CreateDanDto dto)
        {
            return new Domain.Dan
            {
                Datum = dto.Datum,
                Naziv = dto.Naziv,
                Opis = dto.Opis,
                Cena = dto.Cena,
                Kapacitet = dto.Kapacitet
            };
        }
    }
}
