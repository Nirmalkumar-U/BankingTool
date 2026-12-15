using FinPilot.Library.Dto.RequestDto.Budget;

namespace FinPilot.Library.Service
{
    public interface IBudgetService
    {
        Task<HttpResponseMessage> CreateBudgetAccount(CreateBudgetAccountRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetTransactionList(GetBudgetTransactionListRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetNotificationList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> AcceptBudgetTransaction(AcceptBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> RejectBudgetTransaction(RejectBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> ChangeBudgetAccountStatus(ChangeBudgetAccountStatusRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetDropdownList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetToBudgetDropdownListAndBalanceOfBudgetAccount(GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> SaveBudgetTransaction(SaveBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
    }

    public class BudgetService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IBudgetService
    {
        public async Task<HttpResponseMessage> CreateBudgetAccount(CreateBudgetAccountRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.CreateBudgetAccountPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBudgetList(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetBudgetListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBudgetTransactionList(GetBudgetTransactionListRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetBudgetTransactionListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBudgetNotificationList(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetBudgetNotificationListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> AcceptBudgetTransaction(AcceptBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.AcceptBudgetTransactionPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> RejectBudgetTransaction(RejectBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.RejectBudgetTransactionPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> ChangeBudgetAccountStatus(ChangeBudgetAccountStatusRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.ChangeBudgetAccountStatusPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBudgetDropdownList(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetBudgetDropdownListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetToBudgetDropdownListAndBalanceOfBudgetAccount(GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetToBudgetDropdownListAndBalanceOfBudgetAccountPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> SaveBudgetTransaction(SaveBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.SaveBudgetTransactionPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
