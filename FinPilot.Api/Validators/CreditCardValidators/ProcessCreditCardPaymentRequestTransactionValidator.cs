using FinPilot.Library.Dto.RequestDto.CreditCard;
using FluentValidation;

namespace FinPilot.Api.Validators.CreditCardValidators
{
    public class ProcessCreditCardPaymentRequestTransactionValidator : AbstractValidator<ProcessCreditCardPaymentRequestTransaction>
    {
        public ProcessCreditCardPaymentRequestTransactionValidator()
        {
            RuleFor(transaction => transaction.PaymentAmount).Cascade(CascadeMode.Stop).GreaterThan(0);
            RuleFor(transaction => transaction.Description).Cascade(CascadeMode.Stop).MaximumLength(100);
            RuleFor(transaction => transaction.TransactionDate).Cascade(CascadeMode.Stop).NotEmpty();
            RuleFor(transaction => transaction.Fees).Cascade(CascadeMode.Stop).GreaterThanOrEqualTo(0);
        }
    }
}
