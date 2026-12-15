using FinPilot.Library.Dto.RequestDto.Budget;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IBudgetDomain
    {
        Task<HttpResponseMessage> CreateBudgetAccount(CreateBudgetAccountRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetTransactionList(GetBudgetTransactionListRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetNotificationList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> AcceptBudgetTransaction(AcceptBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> RejectBudgetTransaction(RejectBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> ChangeBudgetAccountStatus(ChangeBudgetAccountStatusRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBudgetDropdownList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetToBudgetDropdownListAndBalanceOfBudgetAccount(GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> SaveBudgetTransaction(SaveBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default);
    }

    public class BudgetDomain(IBudgetService budgetService) : IBudgetDomain
    {
        private readonly IBudgetService _budgetService = budgetService;

        public async Task<HttpResponseMessage> CreateBudgetAccount(CreateBudgetAccountRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetService.CreateBudgetAccount(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> GetBudgetList(CancellationToken cancellationToken = default)
        {
            return await _budgetService.GetBudgetList(cancellationToken);
        }

        public async Task<HttpResponseMessage> GetBudgetTransactionList(GetBudgetTransactionListRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetService.GetBudgetTransactionList(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> GetBudgetNotificationList(CancellationToken cancellationToken = default)
        {
            return await _budgetService.GetBudgetNotificationList(cancellationToken);
        }

        public async Task<HttpResponseMessage> AcceptBudgetTransaction(AcceptBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetService.AcceptBudgetTransaction(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> RejectBudgetTransaction(RejectBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetService.RejectBudgetTransaction(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> ChangeBudgetAccountStatus(ChangeBudgetAccountStatusRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetService.ChangeBudgetAccountStatus(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> GetBudgetDropdownList(CancellationToken cancellationToken = default)
        {
            return await _budgetService.GetBudgetDropdownList(cancellationToken);
        }

        public async Task<HttpResponseMessage> GetToBudgetDropdownListAndBalanceOfBudgetAccount(GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetService.GetToBudgetDropdownListAndBalanceOfBudgetAccount(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> SaveBudgetTransaction(SaveBudgetTransactionRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _budgetService.SaveBudgetTransaction(requestObject, cancellationToken);
        }
    }
}
