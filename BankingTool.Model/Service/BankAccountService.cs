using FinPilot.Library.Dto.RequestDto.BankAccount;

namespace FinPilot.Library.Service
{
    public interface IBankAccountService
    {
        public Task<HttpResponseMessage> TransactionList(TransactionListRequestObject requestObject, CancellationToken cancellationToken = default);
    }
    public class BankAccountService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IBankAccountService
    {
        public async Task<HttpResponseMessage> TransactionList(TransactionListRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.TransactionListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
