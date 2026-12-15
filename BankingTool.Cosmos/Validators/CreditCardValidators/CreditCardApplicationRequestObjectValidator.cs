using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class CreditCardApplicationRequestObjectValidator : AbstractValidator<CreditCardApplicationRequestObject>
    {
        public CreditCardApplicationRequestObjectValidator()
        {
            RuleFor(request => request.Request).Cascade(CascadeMode.Stop).NotNull().SetValidator(new CreditCardApplicationRequestValidator());
        }
    }
}
