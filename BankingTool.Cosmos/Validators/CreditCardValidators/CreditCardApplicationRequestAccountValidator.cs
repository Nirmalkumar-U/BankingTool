using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class CreditCardApplicationRequestAccountValidator : AbstractValidator<CreditCardApplicationRequestAccount>
    {
        public CreditCardApplicationRequestAccountValidator()
        {
            RuleFor(account => account.Id).Cascade(CascadeMode.Stop).GreaterThan(0).WithMessage("AccountId is required.");
        }
    }
}
