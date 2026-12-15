using FinPilot.Library.Dto.RequestDto.BankAccount;
using FluentValidation;

namespace FinPilot.Api.Validators.BankAccountValidators
{
    public class GetBankDetailWithoutCustomerAndAccountTypeRequestValidator : AbstractValidator<GetBankDetailWithoutCustomerAndAccountTypeRequestObject>
    {
        public GetBankDetailWithoutCustomerAndAccountTypeRequestValidator()
        {
            RuleFor(request => request.Request)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.Customer)
                .NotNull().WithMessage("Customer is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.Account)
                .NotNull().WithMessage("Account is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.Customer.Id)
                .GreaterThan(0).WithMessage("CustomerId is required.")
                .When(request => request.Request?.Customer is not null);

            RuleFor(request => request.Request!.Account.AccountTypeId)
                .GreaterThan(0).WithMessage("AccountTypeId is required.")
                .When(request => request.Request?.Account is not null);
        }
    }
}
