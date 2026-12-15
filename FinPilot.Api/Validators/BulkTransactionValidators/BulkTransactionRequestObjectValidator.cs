using FinPilot.Library.Dto.RequestDto.BulkTransaction;
using FluentValidation;

namespace FinPilot.Api.Validators.BulkTransactionValidators
{
    public class BulkTransactionRequestObjectValidator : AbstractValidator<BulkTransactionRequestObject>
    {
        public BulkTransactionRequestObjectValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.")
                .NotEmpty().WithMessage("Request must contain at least one transaction.");

            RuleForEach(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .SetValidator(new BulkTransactionRequestValidator())
                .When(request => request.Request is not null);
        }
    }
}
