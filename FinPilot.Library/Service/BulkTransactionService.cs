using FinPilot.Library.Dto.RequestDto.BulkTransaction;

namespace FinPilot.Library.Service
{
    public interface IBulkTransactionService
    {
        Task<HttpResponseMessage> BulkTransaction(BulkTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBulkTransactionInitialLoad(CancellationToken cancellationToken = default);
    }

    public class BulkTransactionService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IBulkTransactionService
    {
        public async Task<HttpResponseMessage> BulkTransaction(BulkTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.BulkTransactionPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBulkTransactionInitialLoad(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetBulkTransactionInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
