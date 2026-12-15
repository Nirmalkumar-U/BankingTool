using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class ProcessCreditCardPaymentRequestObjectValidator : AbstractValidator<ProcessCreditCardPaymentRequestObject>
    {
        public ProcessCreditCardPaymentRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull().SetValidator(new ProcessCreditCardPaymentRequestValidator());
        }
    }
}
