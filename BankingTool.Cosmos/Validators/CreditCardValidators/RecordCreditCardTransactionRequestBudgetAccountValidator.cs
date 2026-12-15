using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class RecordCreditCardTransactionRequestBudgetAccountValidator : AbstractValidator<RecordCreditCardTransactionRequestBudgetAccount>
    {
        public RecordCreditCardTransactionRequestBudgetAccountValidator()
        {
            RuleFor(account => account.Id).Cascade(CascadeMode.Stop).GreaterThan(0);
            RuleFor(account => account.Amount).Cascade(CascadeMode.Stop).GreaterThan(0);
        }
    }
}
