using FinPilot.Library.Dto.RequestDtos;
using FinPilot.Library.Enums;

namespace FinPilot.Library.Dto.RequestDto.Wallet
{
    public class WalletTransferRequestObject
    {
        public WalletTransferRequest Request { get; set; }
    }
    public class WalletTransferRequest
    {
        public WalletTransferRequestWallet Wallet { get; set; }
        public WalletTransferRequestWalletTransaction WalletTransaction { get; set; }
        public List<WalletTransferRequestBudgetAccount> BudgetAccount { get; set; }
        public WalletTransferRequestAccount Account { get; set; }
    }
    public class WalletTransferRequestWallet : RequestId
    {
    }
    public class WalletTransferRequestWalletTransaction
    {
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public TransactionTagEnum TransactionTag { get; set; }
        public DateTime TransactionDate { get; set; }
    }
    public class WalletTransferRequestBudgetAccount : RequestId
    {
        public decimal Amount { get; set; }
    }
    public class WalletTransferRequestAccount : RequestNullableId
    {
    }
}
