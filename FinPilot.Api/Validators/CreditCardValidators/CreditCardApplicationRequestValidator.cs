using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class CreditCardApplicationRequestValidator : AbstractValidator<CreditCardApplicationRequest>
    {
        public CreditCardApplicationRequestValidator()
        {
            RuleFor(request => request.Account).Cascade(CascadeMode.Stop).NotNull().SetValidator(new CreditCardApplicationRequestAccountValidator());
            RuleFor(request => request.Transaction).Cascade(CascadeMode.Stop).NotNull().SetValidator(new CreditCardApplicationRequestTransactionValidator());
        }
    }
}
