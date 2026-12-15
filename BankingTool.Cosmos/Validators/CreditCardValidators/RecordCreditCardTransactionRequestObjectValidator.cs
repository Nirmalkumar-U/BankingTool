using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class RecordCreditCardTransactionRequestObjectValidator : AbstractValidator<RecordCreditCardTransactionRequestObject>
    {
        public RecordCreditCardTransactionRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull().SetValidator(new RecordCreditCardTransactionRequestValidator());
        }
    }
}
