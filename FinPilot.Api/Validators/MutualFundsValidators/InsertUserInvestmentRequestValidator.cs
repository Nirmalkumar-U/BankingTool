using FinPilot.Library.Dto.MutualFunds;
using FluentValidation;

namespace FinPilot.Api.Validators.MutualFundsValidators
{
    public class InsertUserInvestmentRequestValidator : AbstractValidator<InsertUserInvestmentRequest>
    {
        public InsertUserInvestmentRequestValidator()
        {
            RuleFor(request => request.SchemeCodes)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("SchemeCodes is required.")
                .NotEmpty().WithMessage("At least one SchemeCode is required.");

            RuleForEach(request => request.SchemeCodes)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("SchemeCode is required.")
                .When(request => request.SchemeCodes is not null);

            RuleFor(request => request.InstallmentAmount)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("InstallmentAmount must be greater than zero.");
        }
    }
}
