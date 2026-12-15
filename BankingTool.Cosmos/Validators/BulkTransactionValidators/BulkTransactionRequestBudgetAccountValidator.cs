using FinPilot.Library.Dto.RequestDto.BulkTransaction;
using FluentValidation;

namespace FinPilot.Api.Validators.BulkTransactionValidators
{
    public class BulkTransactionRequestBudgetAccountValidator : AbstractValidator<BulkTransactionRequestBudgetAccount>
    {
        public BulkTransactionRequestBudgetAccountValidator()
        {
            RuleFor(account => account.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("BudgetAccountId is required.");

            RuleFor(account => account.Amount)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.");
        }
    }
}
