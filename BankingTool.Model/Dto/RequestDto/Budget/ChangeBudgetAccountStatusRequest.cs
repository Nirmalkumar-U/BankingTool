using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.Budget
{
    public class ChangeBudgetAccountStatusRequestObject
    {
        public ChangeBudgetAccountStatusRequest Request { get; set; }
    }
    public class ChangeBudgetAccountStatusRequest
    {
        public ChangeBudgetAccountStatusRequestBudgetAccount BudgetAccount { get; set; }
    }
    public class ChangeBudgetAccountStatusRequestBudgetAccount : RequestId
    {
    }
}
