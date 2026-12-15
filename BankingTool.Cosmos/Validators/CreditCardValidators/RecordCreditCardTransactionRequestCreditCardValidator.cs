using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class RecordCreditCardTransactionRequestCreditCardValidator : AbstractValidator<RecordCreditCardTransactionRequestCreditCard>
    {
        public RecordCreditCardTransactionRequestCreditCardValidator()
        {
            RuleFor(card => card.Id).Cascade(CascadeMode.Stop).GreaterThan(0).WithMessage("CreditCardId is required.");
        }
    }
}
