using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.Budget
{
    public class GetWalletTransactionListRequestObject
    {
        public GetWalletTransactionListRequest Request { get; set; }
    }

    public class GetWalletTransactionListRequest
    {
        public GetWalletTransactionListRequestWallet Wallet { get; set; }
    }

    public class GetWalletTransactionListRequestWallet : RequestId
    {
    }
}
