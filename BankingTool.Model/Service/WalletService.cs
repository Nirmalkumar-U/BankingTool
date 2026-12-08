namespace FinPilot.Library.Service
{
    public interface IWalletService
    {
        public Task<HttpResponseMessage> GetWalletList(CancellationToken cancellationToken = default);
    }
    public class WalletService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IWalletService
    {
        public async Task<HttpResponseMessage> GetWalletList(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetWalletListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
