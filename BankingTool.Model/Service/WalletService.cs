using FinPilot.Library.Dto.RequestDto.Budget;
using FinPilot.Library.Dto.RequestDto.Wallet;

namespace FinPilot.Library.Service
{
    public interface IWalletService
    {
        Task<HttpResponseMessage> CreateWallet(CreateWalletRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetWalletList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetWalletTransactionList(GetWalletTransactionListRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> ChangeWalletStatus(ChangeWalletStatusRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> DepositWalletAmount(DepositWalletAmountRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetWalletDepositInitialLoad(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetWalletTransferInitialLoad(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> WalletTransfer(WalletTransferRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetWalletBalance(GetWalletBalanceRequestObject requestObject, CancellationToken cancellationToken = default);
    }

    public class WalletService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IWalletService
    {
        public async Task<HttpResponseMessage> CreateWallet(CreateWalletRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.CreateWalletPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetWalletList(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetWalletListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetWalletTransactionList(GetWalletTransactionListRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetWalletTransactionListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> ChangeWalletStatus(ChangeWalletStatusRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.ChangeWalletStatusPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> DepositWalletAmount(DepositWalletAmountRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.DepositWalletAmountPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetWalletDepositInitialLoad(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetWalletDepositInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetWalletTransferInitialLoad(CancellationToken cancellationToken = default)
        {
            using var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetWalletTransferInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> WalletTransfer(WalletTransferRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.WalletTransferPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetWalletBalance(GetWalletBalanceRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            using var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetWalletBalancePath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
