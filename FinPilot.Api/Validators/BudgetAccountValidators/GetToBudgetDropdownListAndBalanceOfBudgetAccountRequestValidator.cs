using FinPilot.Library.Dto.RequestDto.Budget;
using FluentValidation;

namespace FinPilot.Api.Validators.BudgetAccountValidators
{
    public class GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestValidator : AbstractValidator<GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestObject>
    {
        public GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.BudgetAccount)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("BudgetAccount is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.BudgetAccount.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("BudgetAccountId is required.")
                .When(request => request.Request?.BudgetAccount is not null);
        }
    }
}
