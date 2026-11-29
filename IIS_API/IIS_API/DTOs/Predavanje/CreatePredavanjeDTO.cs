using FluentValidation;
using IIS_API.Domain;

namespace IIS_API.DTOs.Predavanje
{
    public class CreatePredavanjeDTO
    {
        public string Tema { get; set; }
        public TipPredavanja TipPredavanja { get; set; }
        public DateTime VremePocetka { get; set; }
        public int TrajanjeUMinutima { get; set; }
        public long DanID { get; set; }
        public List<long> PredavacIDs { get; set; } = new();
    }

    public class CreatePredavanjeValidator : AbstractValidator<CreatePredavanjeDTO>
    {
        public CreatePredavanjeValidator()
        {
            RuleFor(x => x.Tema)
                .NotEmpty().WithMessage("Tema je obavezno polje.")
                .MaximumLength(30).WithMessage("Tema ne sme biti duža od 30 karaktera."); // u bazi je HasMaxLength(30)

            RuleFor(x => x.TipPredavanja)
                .IsInEnum().WithMessage("Tip predavanja nije validan (Otvoreno, Zatvoreno, Radionica).");

            RuleFor(x => x.VremePocetka)
                .NotEmpty().WithMessage("Vreme početka je obavezno polje.");

            RuleFor(x => x.TrajanjeUMinutima)
                .GreaterThan(0).WithMessage("Trajanje mora biti veće od 0 minuta.");

            RuleFor(x => x.DanID)
                .GreaterThan(0).WithMessage("Dan mora biti izabran.");

            RuleFor(x => x.PredavacIDs)
                .NotEmpty().WithMessage("Predavanje mora imati bar jednog predavača.")
                .Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("Isti predavač ne sme biti naveden više puta.");
        }
    }

    public static class CreatePredavanjeDTOExtensions
    {
        public static Domain.Predavanje ToPredavanje(this CreatePredavanjeDTO dto)
        {
            return new Domain.Predavanje
            {
                Tema = dto.Tema,
                TipPredavanja = dto.TipPredavanja,
                VremePocetka = dto.VremePocetka,
                TrajanjeUMinutima = dto.TrajanjeUMinutima,
                DanID = dto.DanID
            };
        }
    }
}
