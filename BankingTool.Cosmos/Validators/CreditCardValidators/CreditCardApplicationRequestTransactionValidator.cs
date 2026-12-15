using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class CreditCardApplicationRequestTransactionValidator : AbstractValidator<CreditCardApplicationRequestTransaction>
    {
        public CreditCardApplicationRequestTransactionValidator()
        {
            RuleFor(transaction => transaction.CardType).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(50);
            RuleFor(transaction => transaction.DesiredLimit).Cascade(CascadeMode.Stop).GreaterThan(0);
        }
    }
}
