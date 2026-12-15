using FinPilot.Library.Dto.RequestDto.BulkTransaction;
using FluentValidation;

namespace FinPilot.Api.Validators.BulkTransactionValidators
{
    public class BulkTransactionRequestAccountValidator : AbstractValidator<BulkTransactionRequestAccount>
    {
        public BulkTransactionRequestAccountValidator()
        {
            RuleFor(account => account.FromAccountId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("FromAccountId is required.");

            RuleFor(account => account.ToAccountId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("ToAccountId is required.");
        }
    }
}
