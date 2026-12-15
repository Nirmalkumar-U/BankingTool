using FinPilot.Library.Dto.RequestDto.Budget;
using FluentValidation;

namespace FinPilot.Api.Validators.BudgetAccountValidators
{
    public class CreateBudgetAccountRequestValidator : AbstractValidator<CreateBudgetAccountRequestObject>
    {
        public CreateBudgetAccountRequestValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.BudgetAccount)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("BudgetAccount is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.BudgetAccount.BudgetName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(100)
                .When(request => request.Request?.BudgetAccount is not null);

            RuleFor(request => request.Request!.BudgetAccount.Amount)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .When(request => request.Request?.BudgetAccount is not null);
        }
    }
}
