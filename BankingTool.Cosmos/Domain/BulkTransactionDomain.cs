using FinPilot.Library.Dto.RequestDto.BulkTransaction;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IBulkTransactionDomain
    {
        Task<HttpResponseMessage> BulkTransaction(BulkTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBulkTransactionInitialLoad(CancellationToken cancellationToken = default);
    }

    public class BulkTransactionDomain(IBulkTransactionService bulkTransactionService) : IBulkTransactionDomain
    {
        private readonly IBulkTransactionService _bulkTransactionService = bulkTransactionService;

        public async Task<HttpResponseMessage> BulkTransaction(BulkTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _bulkTransactionService.BulkTransaction(requestObject, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBulkTransactionInitialLoad(CancellationToken cancellationToken = default)
        {
            return await _bulkTransactionService.GetBulkTransactionInitialLoad(cancellationToken).ConfigureAwait(false);
        }
    }
}
