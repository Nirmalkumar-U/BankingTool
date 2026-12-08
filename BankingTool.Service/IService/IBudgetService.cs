using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.Budget;
using FinPilot.Library.Dto.ResponseDto;

namespace FinFlow.Service.IService
{
    public interface IBudgetService
    {
        Task<ResponseDto<bool>> CreateBudgetAccount(string budgetName, decimal amount);
        Task<ResponseDto<GetBudgetListResponse>> GetBudgetList();
        Task<ResponseDto<GetBudgetTransactionListResponse>> GetBudgetTransactionList(int budgetAccountId);
        Task<ResponseDto<GetBudgetNotificationListResponse>> GetBudgetNotificationList();
        Task<ResponseDto<bool>> AcceptBudgetTransaction(List<AcceptBudgetTransactionRequestBudgetAcccount> BudgetAccount, int BudgetNotificationId);
        Task<ResponseDto<bool>> RejectBudgetTransaction(int BudgetNotificationId);
        Task<ResponseDto<bool>> ChangeBudgetAccountStatus(int budgetAccountId);
        Task<ResponseDto<bool>> GetBudgetDropdownList();
        Task<ResponseDto<decimal>> GetToBudgetDropdownListAndBalanceOfBudgetAccount(int bugetAccountId);
        Task<ResponseDto<bool>> BudgetTransfer(int fromAccountId, List<SaveBudgetTransactionRequestToBudgetAccount> toAccounts, decimal amount, string description);
    }
}
