using FinPilot.Library.Dto.RequestDto.Budget;
using FluentValidation;

namespace FinPilot.Api.Validators.BudgetAccountValidators
{
    public class AcceptBudgetTransactionRequestValidator : AbstractValidator<AcceptBudgetTransactionRequestObject>
    {
        public AcceptBudgetTransactionRequestValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.BudgetAccount)
                .Cascade(CascadeMode.Stop)
                .NotNull().NotEmpty().WithMessage("BudgetAccount is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.BudgetNotification)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("BudgetNotification is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.BudgetNotification.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("BudgetNotificationId is required.")
                .When(request => request.Request?.BudgetNotification is not null);
        }
    }
}
