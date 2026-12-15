using FinPilot.Library.Dto.RequestDto.BudgetPlanner;
using FluentValidation;

namespace FinPilot.Api.Validators.BudgetPlannerValidators
{
    public class DeleteBudgetPlannerRequestValidator : AbstractValidator<DeleteBudgetPlannerRequest>
    {
        public DeleteBudgetPlannerRequestValidator()
        {
            RuleFor(request => request.BudgetPlannerId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("BudgetPlannerId is required.");
        }
    }
}
