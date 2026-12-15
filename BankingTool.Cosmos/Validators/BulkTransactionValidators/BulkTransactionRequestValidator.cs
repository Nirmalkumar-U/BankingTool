using FinPilot.Library.Dto.RequestDto.BulkTransaction;
using FluentValidation;

namespace FinPilot.Api.Validators.BulkTransactionValidators
{
    public class BulkTransactionRequestValidator : AbstractValidator<BulkTransactionRequest>
    {
        public BulkTransactionRequestValidator()
        {
            RuleFor(request => request.TransactionCategory)
                .Cascade(CascadeMode.Stop)
                .IsInEnum().WithMessage("TransactionCategory is not valid.");

            RuleFor(request => request.Account)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Account is required.")
                .SetValidator(new BulkTransactionRequestAccountValidator());

            RuleFor(request => request.Transaction)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Transaction is required.")
                .SetValidator(new BulkTransactionRequestTransactionValidator());

            RuleFor(request => request.BudgetAccount)
                .Cascade(CascadeMode.Stop)
                .Must(accounts => accounts is null || accounts.Count() <= 8)
                .WithMessage("A maximum of 8 budget accounts is allowed.");

            RuleForEach(request => request.BudgetAccount)
                .Cascade(CascadeMode.Stop)
                .SetValidator(new BulkTransactionRequestBudgetAccountValidator())
                .When(request => request.BudgetAccount is not null);
        }
    }
}
