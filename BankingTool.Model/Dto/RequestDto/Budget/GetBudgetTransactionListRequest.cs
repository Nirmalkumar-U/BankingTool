using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.Budget
{
    public class GetBudgetTransactionListRequestObject
    {
        public GetBudgetTransactionListRequest Request { get; set; }
    }

    public class GetBudgetTransactionListRequest
    {
        public GetBudgetTransactionListRequestBudgetAccount BudgetAccount { get; set; }
    }

    public class GetBudgetTransactionListRequestBudgetAccount : RequestId
    {
    }
}
