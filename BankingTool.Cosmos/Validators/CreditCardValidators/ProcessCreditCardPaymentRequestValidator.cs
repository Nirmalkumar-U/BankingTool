using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class ProcessCreditCardPaymentRequestValidator : AbstractValidator<ProcessCreditCardPaymentRequest>
    {
        public ProcessCreditCardPaymentRequestValidator()
        {
            RuleFor(request => request.CreditCard).Cascade(CascadeMode.Stop).NotNull().SetValidator(new ProcessCreditCardPaymentRequestCreditCardValidator());
            RuleFor(request => request.Transaction).Cascade(CascadeMode.Stop).NotNull().SetValidator(new ProcessCreditCardPaymentRequestTransactionValidator());
        }
    }
}
