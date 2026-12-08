using FinPilot.Library.Dto.RequestDto.BankAccount;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IBankAccountDomain
    {
        public Task<HttpResponseMessage> TransactionList(TransactionListRequestObject requestObject, CancellationToken cancellationToken = default);
    }
    public class BankAccountDomain(IBankAccountService bankAccountService) : IBankAccountDomain
    {
        private readonly IBankAccountService _bankAccountService = bankAccountService;
        public async Task<HttpResponseMessage> TransactionList(TransactionListRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _bankAccountService.TransactionList(requestObject, cancellationToken);
        }
    }
}
