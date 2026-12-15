using FinPilot.Library.Dto.RequestDto.BudgetPlanner;
using FluentValidation;

namespace FinPilot.Api.Validators.BudgetPlannerValidators
{
    public class UpdateBudgetPlannerRequestValidator : AbstractValidator<UpdateBudgetPlannerRequestObject>
    {
        public UpdateBudgetPlannerRequestValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.BudgetPlanner)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("BudgetPlanner is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.BudgetPlanner.BudgetPlannerId)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("BudgetPlannerId is required.")
                .When(request => request.Request?.BudgetPlanner is not null);

            RuleFor(request => request.Request!.BudgetPlanner.PlanName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().MaximumLength(100).WithMessage("PlanName is required.")
                .When(request => request.Request?.BudgetPlanner is not null);

            RuleFor(request => request.Request!.BudgetPlanner.Description)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().MaximumLength(500).WithMessage("Description is required.")
                .When(request => request.Request?.BudgetPlanner is not null);

            RuleFor(request => request.Request!.BudgetPlanner.TotalBudget)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("TotalBudget is required.")
                .When(request => request.Request?.BudgetPlanner is not null);

            RuleForEach(request => request.Request!.BudgetPlanner.BudgetItems).ChildRules(item =>
            {
                item.RuleFor(budgetItem => budgetItem.BudgetName)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().MaximumLength(100).WithMessage("BudgetName is required.");

                item.RuleFor(budgetItem => budgetItem.AllocatedAmount)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("AllocatedAmount is required.");
            }).When(request => request.Request?.BudgetPlanner?.BudgetItems is not null);
        }
    }
}
