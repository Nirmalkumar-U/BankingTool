using FinPilot.Library.Dto.RequestDto.CreditCard;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface ICreditCardDomain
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

    public class CreditCardDomain(ICreditCardService creditCardService) : ICreditCardDomain
    {
        private readonly ICreditCardService _creditCardService = creditCardService;

        public async Task<HttpResponseMessage> GetCreditCardDashboardInitialLoad(CancellationToken cancellationToken = default) 
        {
            return await _creditCardService.GetCreditCardDashboardInitialLoad(cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> GetCustomerCreditCards(CancellationToken cancellationToken = default) 
        {
            return await _creditCardService.GetCustomerCreditCards(cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> ApplyCreditCard(CreditCardApplicationRequestObject requestObject, CancellationToken cancellationToken = default) 
        {
            return await _creditCardService.ApplyCreditCard(requestObject, cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> GetCardDetails(int creditCardId, CancellationToken cancellationToken = default) 
        {
            return await _creditCardService.GetCardDetails(creditCardId, cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> UpdateCardLimit(int creditCardId, decimal newLimit, CancellationToken cancellationToken = default) 
        {
            return await _creditCardService.UpdateCardLimit(creditCardId, newLimit, cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> CloseCreditCard(int creditCardId, string closureReason, CancellationToken cancellationToken = default) 
        {
            return await _creditCardService.CloseCreditCard(creditCardId, closureReason, cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> BlockCreditCard(int creditCardId, string blockReason, CancellationToken cancellationToken = default) 
        {
            return await _creditCardService.BlockCreditCard(creditCardId, blockReason, cancellationToken).ConfigureAwait(false);
        }
        public async Task<HttpResponseMessage> UnblockCreditCard(int creditCardId, CancellationToken cancellationToken = default) 
        {
            return await _creditCardService.UnblockCreditCard(creditCardId, cancellationToken).ConfigureAwait(false);
        }
    }
}
