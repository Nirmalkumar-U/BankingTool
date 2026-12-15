using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.Budget
{
    public class GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestObject
    {
        public GetToBudgetDropdownListAndBalanceOfBudgetAccountRequest Request { get; set; }
    }
    public class GetToBudgetDropdownListAndBalanceOfBudgetAccountRequest
    {
        public GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestBudgetAccount BudgetAccount { get; set; }
    }
    public class GetToBudgetDropdownListAndBalanceOfBudgetAccountRequestBudgetAccount : RequestId
    {
    }
}
