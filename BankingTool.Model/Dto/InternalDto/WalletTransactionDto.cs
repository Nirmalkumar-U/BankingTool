using FinPilot.Library.Model;

namespace FinPilot.Library.Dto.InternalDto
{
    public class WalletTransactionDto
    {
        public WalletAccount WalletAccount { get; set; }
        public WalletTransaction WalletTransaction { get; set; }
        public WalletTransactionDetail WalletTransactionDetail { get; set; }
    }
}
