using FluentValidation;

namespace FinPilot.Api.Validators.MutualFundsValidators
{
    public class SaveSchemesRequestValidator : AbstractValidator<List<string>>
    {
        public SaveSchemesRequestValidator()
        {
            RuleFor(codes => codes)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Scheme codes are required.")
                .NotEmpty().WithMessage("At least one scheme code is required.");

            RuleForEach(codes => codes)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("SchemeCode is required.")
                .When(codes => codes is not null);
        }
    }
}
