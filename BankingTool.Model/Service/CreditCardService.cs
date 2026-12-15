using FinPilot.Library.Dto.RequestDto.CreditCard;

namespace FinPilot.Library.Service
{
    public interface ICreditCardService
    {
        Task<HttpResponseMessage> GetCreditCardDashboardInitialLoad(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetCustomerCreditCards(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> ApplyCreditCard(CreditCardApplicationRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetCardDetails(int creditCardId, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> UpdateCardLimit(int creditCardId, decimal newLimit, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> CloseCreditCard(int creditCardId, string closureReason, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> BlockCreditCard(int creditCardId, string blockReason, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> UnblockCreditCard(int creditCardId, CancellationToken cancellationToken = default);
    }

    public class CreditCardService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), ICreditCardService
    {
        public async Task<HttpResponseMessage> GetCreditCardDashboardInitialLoad(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetCreditCardDashboardInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetCustomerCreditCards(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetCustomerCreditCardsPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> ApplyCreditCard(CreditCardApplicationRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.ApplyCreditCardPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetCardDetails(int creditCardId, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetCardDetailsPath, new Dictionary<string, string> { ["creditCardId"] = creditCardId.ToString() });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> UpdateCardLimit(int creditCardId, decimal newLimit, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.UpdateCardLimitPath, new Dictionary<string, string> { ["creditCardId"] = creditCardId.ToString(), ["newLimit"] = newLimit.ToString(System.Globalization.CultureInfo.InvariantCulture) });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> CloseCreditCard(int creditCardId, string closureReason, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.CloseCreditCardPath, new Dictionary<string, string> { ["creditCardId"] = creditCardId.ToString(), ["closureReason"] = closureReason });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> BlockCreditCard(int creditCardId, string blockReason, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.BlockCreditCardPath, new Dictionary<string, string> { ["creditCardId"] = creditCardId.ToString(), ["blockReason"] = blockReason });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> UnblockCreditCard(int creditCardId, CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.UnblockCreditCardPath, new Dictionary<string, string> { ["creditCardId"] = creditCardId.ToString() });
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
