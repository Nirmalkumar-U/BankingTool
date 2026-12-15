using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface ICreditCardStatementDomain
    {
        Task<HttpResponseMessage> GetStatementHistory(int creditCardId, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetStatementWithDetails(int statementId, CancellationToken cancellationToken = default);
    }

    public class CreditCardStatementDomain(ICreditCardStatementService statementService) : ICreditCardStatementDomain
    {
        private readonly ICreditCardStatementService _statementService = statementService;

        public async Task<HttpResponseMessage> GetStatementHistory(int creditCardId, CancellationToken cancellationToken = default) 
        {
            return await _statementService.GetStatementHistory(creditCardId, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetStatementWithDetails(int statementId, CancellationToken cancellationToken = default)
        {
            return await _statementService.GetStatementWithDetails(statementId, cancellationToken).ConfigureAwait(false);
        }
    }
}
