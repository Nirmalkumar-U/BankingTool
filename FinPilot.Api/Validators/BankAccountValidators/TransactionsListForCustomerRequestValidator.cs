using FinPilot.Library.Dto.RequestDto.BankAccount;
using FluentValidation;

namespace FinPilot.Api.Validators.BankAccountValidators
{
    public class TransactionsListForCustomerRequestValidator : AbstractValidator<TransactionsListForCustomerRequestObject>
    {
        public TransactionsListForCustomerRequestValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.Customer)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Customer is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.Account)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Account is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.Bank)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Bank is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.Customer.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("CustomerId is required.")
                .When(request => request.Request?.Customer is not null);

            RuleFor(request => request.Request!.Account.AccountTypeId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("AccountTypeId is required.")
                .When(request => request.Request?.Account is not null);

            RuleFor(request => request.Request!.Bank.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("BankId is required.")
                .When(request => request.Request?.Bank is not null);
        }
    }
}
