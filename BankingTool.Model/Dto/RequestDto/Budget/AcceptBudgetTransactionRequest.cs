using FinPilot.Library.Dto.RequestDtos;

namespace FinPilot.Library.Dto.RequestDto.Budget
{
    public class AcceptBudgetTransactionRequestObject
    {
        public AcceptBudgetTransactionRequest Request { get; set; }
    }
    public class AcceptBudgetTransactionRequest
    {
        public List<AcceptBudgetTransactionRequestBudgetAcccount> BudgetAccount { get; set; }
        public AcceptBudgetTransactionRequestBudgetNotification BudgetNotification { get; set; }
    }
    public class AcceptBudgetTransactionRequestBudgetAcccount : RequestId
    {
        public decimal Amount { get; set; }
    }
    public class AcceptBudgetTransactionRequestBudgetNotification : RequestId
    {
    }
}
