using FinPilot.Library.Dto.RequestDto.Budget;
using FinPilot.Library.Dto.RequestDto.Wallet;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IWalletDomain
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

    public class WalletDomain(IWalletService walletService) : IWalletDomain
    {
        private readonly IWalletService _walletService = walletService;

        public async Task<HttpResponseMessage> CreateWallet(CreateWalletRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _walletService.CreateWallet(requestObject, cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> GetWalletList(CancellationToken cancellationToken = default) 
        { 
            return await _walletService.GetWalletList(cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> GetWalletTransactionList(GetWalletTransactionListRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _walletService.GetWalletTransactionList(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> ChangeWalletStatus(ChangeWalletStatusRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _walletService.ChangeWalletStatus(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> DepositWalletAmount(DepositWalletAmountRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _walletService.DepositWalletAmount(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> GetWalletDepositInitialLoad(CancellationToken cancellationToken = default) 
        { 
            return await _walletService.GetWalletDepositInitialLoad(cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> GetWalletTransferInitialLoad(CancellationToken cancellationToken = default) 
        { 
            return await _walletService.GetWalletTransferInitialLoad(cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> WalletTransfer(WalletTransferRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _walletService.WalletTransfer(requestObject, cancellationToken).ConfigureAwait(false); 
        }
        public async Task<HttpResponseMessage> GetWalletBalance(GetWalletBalanceRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _walletService.GetWalletBalance(requestObject, cancellationToken).ConfigureAwait(false); 
        }
    }
}
