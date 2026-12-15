using FinPilot.Library.Dto.RequestDto.BankAccount;
using FluentValidation;

namespace FinPilot.Api.Validators.BankAccountValidators
{
    public class DepositAmountRequestValidator : AbstractValidator<DepositAmountRequestObject>
    {
        public DepositAmountRequestValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.Account)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Account is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.Transaction)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Transaction is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.Account.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("AccountId is required.")
                .When(request => request.Request?.Account is not null);

            RuleFor(request => request.Request!.Transaction.Amount)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.")
                .When(request => request.Request?.Transaction is not null);

            RuleFor(request => request.Request!.Transaction.Description)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(100)
                .When(request => request.Request?.Transaction is not null);

            RuleFor(request => request.Request!.Transaction.TransactionDate)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .When(request => request.Request?.Transaction is not null);
        }
    }
}
