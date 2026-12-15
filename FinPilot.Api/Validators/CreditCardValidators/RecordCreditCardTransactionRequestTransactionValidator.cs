using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class RecordCreditCardTransactionRequestTransactionValidator : AbstractValidator<RecordCreditCardTransactionRequestTransaction>
    {
        public RecordCreditCardTransactionRequestTransactionValidator()
        {
            RuleFor(transaction => transaction.TransactionType).Cascade(CascadeMode.Stop).IsInEnum();
            RuleFor(transaction => transaction.Amount).Cascade(CascadeMode.Stop).GreaterThan(0);
            RuleFor(transaction => transaction.Description).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100);
            RuleFor(transaction => transaction.MerchantName).Cascade(CascadeMode.Stop).NotEmpty().MaximumLength(100);
            RuleFor(transaction => transaction.TransactionDate).Cascade(CascadeMode.Stop).NotEmpty();
        }
    }
}
