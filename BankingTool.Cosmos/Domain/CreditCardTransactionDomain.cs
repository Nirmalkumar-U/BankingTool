using FinPilot.Library.Dto.RequestDto.CreditCard;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface ICreditCardTransactionDomain
    {
        Task<HttpResponseMessage> RecordTransaction(RecordCreditCardTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> ProcessPayment(ProcessCreditCardPaymentRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetTransactionHistory(int creditCardId, CancellationToken cancellationToken = default);
    }

    public class CreditCardTransactionDomain(ICreditCardTransactionService transactionService) : ICreditCardTransactionDomain
    {
        private readonly ICreditCardTransactionService _transactionService = transactionService;

        public async Task<HttpResponseMessage> RecordTransaction(RecordCreditCardTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _transactionService.RecordTransaction(requestObject, cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> ProcessPayment(ProcessCreditCardPaymentRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _transactionService.ProcessPayment(requestObject, cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> GetTransactionHistory(int creditCardId, CancellationToken cancellationToken = default) 
        {
            return await _transactionService.GetTransactionHistory(creditCardId, cancellationToken).ConfigureAwait(false);
        }
    }
}
