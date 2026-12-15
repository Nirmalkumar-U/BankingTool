using FinPilot.Library.Enums;
using FinPilot.Library.Model;

namespace FinPilot.Library.Dto.InternalDto
{
    public class BulkTransactionDto
    {
        public TransactionCategoryEnum TransactionCategory { get; set; }
        public Account FromAccount { get; set; }
        public Account ToAccount { get; set; }
        public Transaction Transaction { get; set; }
        public TransactionDetail FromTransactionDetail { get; set; }
        public TransactionDetail ToTransactionDetail { get; set; }
        public BudgetNotification BudgetNotification { get; set; }
        public List<BudgetTransactionDto> BudgetTransaction { get; set; } = [];
    }
}
