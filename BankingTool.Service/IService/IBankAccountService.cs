using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.RequestDto.BankAccount;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Enums;

namespace FinFlow.Service.IService
{
    public interface IBankAccountService
    {
        Task<ResponseDto<bool>> GetCreateAccountInitialLoad();
        Task<ResponseDto<bool>> CreateAccount(CreateAccountRequest model);
        Task<ResponseDto<bool>> GetBankDetailsDropDownWithoutCustomerAndAccountType(int customerId, int accountTypeId);
        Task<ResponseDto<bool>> IsCustomerHasCreditCardInThatBank(int customerId, int bankId);
        Task<ResponseDto<GetTransactionsListResponse>> TransactionsListForCustomer(int bankId, int accountTypeId, int customerId);
        Task<ResponseDto<bool>> BankDropDownList();
        Task<ResponseDto<bool>> GetAccountTypeDropDownListByCustomerIdAndBankId(int customerId, int bankId);
        Task<ResponseDto<bool>> GetTransferAmountInitialLoad();
        Task<ResponseDto<bool>> GetCustomerAccountsForCreditCard();
        Task<ResponseDto<decimal>> GetAccountBalance(int accountId);
        Task<ResponseDto<bool>> TransferAmount(int fromAccountId, int toAccountId, decimal amount, string description, DateTime transactionDate, TransactionTagEnum transactionTag, List<TransferAmountRequestBudgetAccount> budgetAccount);
        Task<ResponseDto<bool>> GetSelfTransferInitialLoad();
        Task<ResponseDto<bool>> GetToAccountListExcludedByAccountId(int accountId);
        Task<ResponseDto<bool>> DepositAmount(int accountId, decimal amount, string description, DateTime transactionDate, List<DepositAmountRequestBudgetAccount> budgetAccount);
        Task<ResponseDto<bool>> CashWithdraw(int accountId, decimal amount, string description, DateTime transactionDate, List<CashWithdrawRequestBudgetAccount> budgetAccount);
        Task<ResponseDto<GetTransactionsListResponse>> TransactionsList(TransactionListRequest request);
        Task<ResponseDto<GetDashBoardInitialLoadResponse>> GetDashBoardInitialLoad();
    }
}
