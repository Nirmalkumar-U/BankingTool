using FinPilot.Library.Dto.RequestDto.BankAccount;
using FluentValidation;

namespace FinPilot.Api.Validators.BankAccountValidators
{
    public class GetToAccountListExcludedByAccountIdRequestValidator : AbstractValidator<GetToAccountListExcludedByAccountIdRequestObject>
    {
        public GetToAccountListExcludedByAccountIdRequestValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.Account)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Account is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.Account.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("AccountId is required.")
                .When(request => request.Request?.Account is not null);
        }
    }
}
