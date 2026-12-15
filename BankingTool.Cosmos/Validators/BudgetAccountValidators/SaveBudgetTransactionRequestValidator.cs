using FinPilot.Library.Dto.RequestDto.Budget;
using FluentValidation;

namespace FinPilot.Api.Validators.BudgetAccountValidators
{
    public class SaveBudgetTransactionRequestValidator : AbstractValidator<SaveBudgetTransactionRequestObject>
    {
        public SaveBudgetTransactionRequestValidator()
        {
            RuleFor(request => request.Request)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("Request is required.");

            RuleFor(request => request.Request!.FromBudgetAccount)
                .Cascade(CascadeMode.Stop)
                .NotNull().WithMessage("FromBudgetAccount is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.ToBudgetAccount)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .NotEmpty()
                .WithMessage("ToBudgetAccount is required.")
                .When(request => request.Request is not null);

            RuleFor(request => request.Request!.FromBudgetAccount.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .WithMessage("FromBudgetAccountId is required.")
                .When(request => request.Request?.FromBudgetAccount is not null);

            RuleFor(request => request.Request!.FromBudgetAccount.Amount)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0)
                .When(request => request.Request?.FromBudgetAccount is not null);

            RuleFor(request => request.Request!.FromBudgetAccount.Description)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(100)
                .When(request => request.Request?.FromBudgetAccount is not null);

            RuleForEach(request => request.Request!.ToBudgetAccount).ChildRules(toAccount =>
            {
                toAccount.RuleFor(account => account.Id)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("BudgetAccountId is required.");

                toAccount.RuleFor(account => account.Amount)
                .Cascade(CascadeMode.Stop)
                .GreaterThan(0).WithMessage("Amount must be greater than zero.");
            }).When(request => request.Request?.ToBudgetAccount is not null);
        }
    }
}
