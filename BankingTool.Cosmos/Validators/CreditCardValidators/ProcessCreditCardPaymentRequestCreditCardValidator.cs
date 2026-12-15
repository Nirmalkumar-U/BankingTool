using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class ProcessCreditCardPaymentRequestCreditCardValidator : AbstractValidator<ProcessCreditCardPaymentRequestCreditCard>
    {
        public ProcessCreditCardPaymentRequestCreditCardValidator()
        {
            RuleFor(card => card.Id).Cascade(CascadeMode.Stop).GreaterThan(0).WithMessage("CreditCardId is required.");
        }
    }
}
