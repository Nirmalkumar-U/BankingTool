using FinPilot.Library.Dto.MutualFunds;

namespace FinPilot.Library.Service
{
    public interface IMutualFundsService
    {
        Task<HttpResponseMessage> GetAllMutualFunds(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetUserInvestmentProfile(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetAllMutualFundsInDB(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetAllUserInvestment(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> SaveSchemes(List<string> codes, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> InsertUserInvestment(InsertUserInvestmentRequest request, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> InsertDailyMutualFundValue(CancellationToken cancellationToken = default);
    }

    public class MutualFundsService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IMutualFundsService
    {
        public async Task<HttpResponseMessage> GetAllMutualFunds(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetAllMutualFundsPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetUserInvestmentProfile(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetUserInvestmentProfilePath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetAllMutualFundsInDB(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetAllMutualFundsInDBPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetAllUserInvestment(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetAllUserInvestmentPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> SaveSchemes(List<string> codes, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(codes, EndpointPaths.EndpointPaths.SaveSchemesPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> InsertUserInvestment(InsertUserInvestmentRequest requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.InsertUserInvestmentPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> InsertDailyMutualFundValue(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.InsertDailyMutualFundValuePath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
