using FluentValidation;
using FinPilot.Library.Dto.RequestDto.BankAccount;

namespace FinPilot.Api.Validators.BankAccountValidators
{
    public class TransactionListRequestValidator : AbstractValidator<TransactionListRequestObject>
    {
        public TransactionListRequestValidator()
        {
            RuleFor(request => request.Request)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request.Account)
                .NotNull().WithMessage("Account is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request.Transaction)
                .NotNull().WithMessage("Transaction is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request.Account.Id)
                .GreaterThan(0).WithMessage("AccountId is required.")
                .When(request => request.Request?.Account is not null);
        }
    }
}
