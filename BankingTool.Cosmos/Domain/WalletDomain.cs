using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IWalletDomain
    {
        public Task<HttpResponseMessage> GetWalletList(CancellationToken cancellationToken = default);
    }
    public class WalletDomain(IWalletService walletService) : IWalletDomain
    {
        private readonly IWalletService _walletService = walletService;
        public async Task<HttpResponseMessage> GetWalletList(CancellationToken cancellationToken = default)
        {
            return await _walletService.GetWalletList(cancellationToken);
        }
    }
}
