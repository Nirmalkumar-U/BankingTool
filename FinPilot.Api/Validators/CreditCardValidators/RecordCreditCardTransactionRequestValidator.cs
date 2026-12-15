using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class RecordCreditCardTransactionRequestValidator : AbstractValidator<RecordCreditCardTransactionRequest>
    {
        public RecordCreditCardTransactionRequestValidator()
        {
            RuleFor(request => request.CreditCard).Cascade(CascadeMode.Stop).NotNull().SetValidator(new RecordCreditCardTransactionRequestCreditCardValidator());
            RuleFor(request => request.Transaction).Cascade(CascadeMode.Stop).NotNull().SetValidator(new RecordCreditCardTransactionRequestTransactionValidator());
            RuleFor(request => request.BudgetAccounts).Cascade(CascadeMode.Stop).NotNull();
            RuleForEach(request => request.BudgetAccounts).Cascade(CascadeMode.Stop).SetValidator(new RecordCreditCardTransactionRequestBudgetAccountValidator()).When(request => request.BudgetAccounts is not null);
        }
    }
}
