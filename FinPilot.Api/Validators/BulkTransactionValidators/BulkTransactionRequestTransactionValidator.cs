using FinPilot.Library.Dto.RequestDto.BulkTransaction;
using FluentValidation;

namespace FinPilot.Api.Validators.BulkTransactionValidators
{
    public class BulkTransactionRequestTransactionValidator : AbstractValidator<BulkTransactionRequestTransaction>
    {
        public BulkTransactionRequestTransactionValidator()
        {
            RuleFor(transaction => transaction.Amount)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.");

            RuleFor(transaction => transaction.Description)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(150).WithMessage("Description cannot exceed 150 characters.");

            RuleFor(transaction => transaction.TransactionDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("TransactionDate is required.")
                .LessThan(DateTime.Now.AddDays(1)).WithMessage("TransactionDate must be before tomorrow.");

            RuleFor(transaction => transaction.TransactionTag)
                .Cascade(CascadeMode.Stop)
                .IsInEnum().WithMessage("TransactionTag is not valid.");
        }
    }
}
