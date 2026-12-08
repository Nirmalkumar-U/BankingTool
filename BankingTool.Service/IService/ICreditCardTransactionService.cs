using FinPilot.Library;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.CreditCard;
using FinPilot.Library.Dto.ResponseDto.CreditCard;

namespace FinFlow.Service.IService
{
    public interface ICreditCardTransactionService
    {
        Task<ResponseDto<bool>> RecordTransaction(int creditCardId, TransactionType transactionType,
            decimal amount, string description, string merchantName, List<RecordCreditCardTransactionRequestBudgetAccount> budgetAccounts, DateTime transactionDate);
        Task<ResponseDto<bool>> ProcessPayment(int creditCardId, decimal paymentAmount, string description, DateTime transactionDate, decimal fees);
        Task<ResponseDto<TransactionResponseListObject>> GetTransactionHistory(int creditCardId);
    }
}
