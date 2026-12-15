namespace FinPilot.Library.Service
{
    public interface ICreditCardStatementService
    {
        Task<HttpResponseMessage> GetStatementHistory(int creditCardId, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetStatementWithDetails(int statementId, CancellationToken cancellationToken = default);
    }

    public class CreditCardStatementService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), ICreditCardStatementService
    {
        public async Task<HttpResponseMessage> GetStatementHistory(int creditCardId, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetStatementHistoryPath, new Dictionary<string, string> { ["creditCardId"] = creditCardId.ToString() });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetStatementWithDetails(int statementId, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetStatementWithDetailsPath, new Dictionary<string, string> { ["statementId"] = statementId.ToString() });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
