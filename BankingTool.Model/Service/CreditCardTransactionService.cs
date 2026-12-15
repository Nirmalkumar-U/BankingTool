using FinPilot.Library.Dto.RequestDto.CreditCard;

namespace FinPilot.Library.Service
{
    public interface ICreditCardTransactionService
    {
        Task<HttpResponseMessage> RecordTransaction(RecordCreditCardTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> ProcessPayment(ProcessCreditCardPaymentRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetTransactionHistory(int creditCardId, CancellationToken cancellationToken = default);
    }

    public class CreditCardTransactionService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), ICreditCardTransactionService
    {
        public async Task<HttpResponseMessage> RecordTransaction(RecordCreditCardTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.RecordTransactionPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> ProcessPayment(ProcessCreditCardPaymentRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.ProcessPaymentPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetTransactionHistory(int creditCardId, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetTransactionHistoryPath, new Dictionary<string, string> { ["creditCardId"] = creditCardId.ToString() });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
