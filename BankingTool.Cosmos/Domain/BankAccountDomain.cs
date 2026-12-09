using FinPilot.Library.Dto.RequestDto.BankAccount;
using FinPilot.Library.Service;

namespace FinPilot.Api.Domain
{
    public interface IBankAccountDomain
    {
        Task<HttpResponseMessage> GetCreateAccountInitialLoad(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> CreateAccount(CreateAccountRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetBankDetailsWithoutCustomerAndAccountType(GetBankDetailWithoutCustomerAndAccountTypeRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> IsCustomerHasCreditCardInThatBank(IsCustomerHasCreditCardInThatBankRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> TransactionsListForCustomer(TransactionsListForCustomerRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> TransactionList(TransactionListRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> BankDropDownList(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetAccountTypeDropDownListByCustomerIdAndBankId(GetAccountTypeDropDownListRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetTransferAmountInitialLoad(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetCustomerAccountsForCreditCard(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetAccountBalance(GetAccountBalanceRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> TransferAmount(TransferAmountRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetSelfTransferInitialLoad(CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetToAccountListExcludedByAccountId(GetToAccountListExcludedByAccountIdRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> DepositAmount(DepositAmountRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> CashWithdraw(CashWithdrawRequestObject requestObject, CancellationToken cancellationToken = default);
        Task<HttpResponseMessage> GetDashBoardInitialLoad(CancellationToken cancellationToken = default);
    }
    public class BankAccountDomain(IBankAccountService bankAccountService) : IBankAccountDomain
    {
        private readonly IBankAccountService _bankAccountService = bankAccountService;

        public async Task<HttpResponseMessage> GetCreateAccountInitialLoad(CancellationToken cancellationToken = default)
        {
            return await _bankAccountService.GetCreateAccountInitialLoad(cancellationToken);
        }

        public async Task<HttpResponseMessage> CreateAccount(CreateAccountRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _bankAccountService.CreateAccount(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> GetBankDetailsWithoutCustomerAndAccountType(GetBankDetailWithoutCustomerAndAccountTypeRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            return await _bankAccountService.GetBankDetailsWithoutCustomerAndAccountType(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> IsCustomerHasCreditCardInThatBank(IsCustomerHasCreditCardInThatBankRequestObject requestObject, CancellationToken cancellationToken = default) 
        {
            return await _bankAccountService.IsCustomerHasCreditCardInThatBank(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> TransactionsListForCustomer(TransactionsListForCustomerRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.TransactionsListForCustomer(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> TransactionList(TransactionListRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.TransactionList(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> BankDropDownList(CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.BankDropDownList(cancellationToken);
        }

        public async Task<HttpResponseMessage> GetAccountTypeDropDownListByCustomerIdAndBankId(GetAccountTypeDropDownListRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.GetAccountTypeDropDownListByCustomerIdAndBankId(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> GetTransferAmountInitialLoad(CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.GetTransferAmountInitialLoad(cancellationToken);
        }

        public async Task<HttpResponseMessage> GetCustomerAccountsForCreditCard(CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.GetCustomerAccountsForCreditCard(cancellationToken);
        }

        public async Task<HttpResponseMessage> GetAccountBalance(GetAccountBalanceRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.GetAccountBalance(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> TransferAmount(TransferAmountRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.TransferAmount(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> GetSelfTransferInitialLoad(CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.GetSelfTransferInitialLoad(cancellationToken);
        }

        public async Task<HttpResponseMessage> GetToAccountListExcludedByAccountId(GetToAccountListExcludedByAccountIdRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.GetToAccountListExcludedByAccountId(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> DepositAmount(DepositAmountRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.DepositAmount(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> CashWithdraw(CashWithdrawRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            return await _bankAccountService.CashWithdraw(requestObject, cancellationToken);
        }

        public async Task<HttpResponseMessage> GetDashBoardInitialLoad(CancellationToken cancellationToken = default) 
        {
            return await _bankAccountService.GetDashBoardInitialLoad(cancellationToken);
        }
    }
}
