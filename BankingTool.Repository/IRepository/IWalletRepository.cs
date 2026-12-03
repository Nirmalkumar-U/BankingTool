using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.InternalDto;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Model;

namespace FinFlow.Repository.IRepository
{
    public interface IWalletRepository
    {
        Task<WalletAccount> GetLastWalletAccount();
        Task<bool> CreateWalletAccount(WalletAccount walletAccount, WalletTransaction walletTransaction, WalletTransactionDetail walletTransactionDetails);
        Task<List<GetWalletList>> GetWalletList();
        Task<WalletAccount> GetWalletById(int walletId);
        Task<List<GetWalletTransactionList>> GetWalletTransactionList(int walletId);
        Task<bool> ChangeWalletStatus(int walletId);
        Task<WalletTransaction> GetLastWalletTransaction(int walletAccountId);
        Task<WalletAccount> GetWalletAccount(int walletAccountId);
        bool SaveTransactions(WalletTransactionDto walletDetails, List<BudgetTransactionDto> budgetTransactionDetail, AccountTransactionsDto accountDetails);
        Task<List<DropDownDto>> GetFromWalletAccountListByCustomerId();
        Task<List<DropDownDto>> GetToWalletAccountListByCustomerId();
        Task<decimal> GetWalletBalance(int accountId);
    }
}
