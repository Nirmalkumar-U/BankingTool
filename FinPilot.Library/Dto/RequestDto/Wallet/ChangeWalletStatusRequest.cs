using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.Wallet
{
    public class ChangeWalletStatusRequestObject
    {
        public ChangeWalletStatusRequest Request { get; set; }
    }
    public class ChangeWalletStatusRequest
    {
        public ChangeWalletStatusRequestWallet Wallet { get; set; }
    }
    public class ChangeWalletStatusRequestWallet : RequestId
    {
    }
}
