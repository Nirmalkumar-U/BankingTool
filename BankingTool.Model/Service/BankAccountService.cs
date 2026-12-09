using FinPilot.Library.Dto.RequestDto.BankAccount;

namespace FinPilot.Library.Service
{
    public interface IBankAccountService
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
    public class BankAccountService(IHttpClientFactory httpClientFactory, Microsoft.AspNetCore.Http.IHttpContextAccessor httpContextAccessor)
        : BaseFinFlowApiService(httpClientFactory, httpContextAccessor), IBankAccountService
    {
        public async Task<HttpResponseMessage> GetCreateAccountInitialLoad(CancellationToken cancellationToken = default)
        {
            var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetCreateAccountInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> CreateAccount(CreateAccountRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.CreateAccountPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetBankDetailsWithoutCustomerAndAccountType(GetBankDetailWithoutCustomerAndAccountTypeRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetBankDetailsWithoutCustomerAndAccountTypePath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> IsCustomerHasCreditCardInThatBank(IsCustomerHasCreditCardInThatBankRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.IsCustomerHasCreditCardInThatBankPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> TransactionsListForCustomer(TransactionsListForCustomerRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.TransactionsListForCustomerPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> TransactionList(TransactionListRequestObject requestObject, CancellationToken cancellationToken = default)
        {
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.TransactionListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> BankDropDownList(CancellationToken cancellationToken = default) 
        { 
            var request = CreateGetRequest(EndpointPaths.EndpointPaths.BankDropDownListPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetAccountTypeDropDownListByCustomerIdAndBankId(GetAccountTypeDropDownListRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetAccountTypeDropDownListByCustomerIdAndBankIdPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetTransferAmountInitialLoad(CancellationToken cancellationToken = default) 
        { 
            var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetTransferAmountInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetCustomerAccountsForCreditCard(CancellationToken cancellationToken = default) 
        { 
            var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetCustomerAccountsForCreditCardPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetAccountBalance(GetAccountBalanceRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetAccountBalancePath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> TransferAmount(TransferAmountRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.TransferAmountPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetSelfTransferInitialLoad(CancellationToken cancellationToken = default) 
        { 
            var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetSelfTransferInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetToAccountListExcludedByAccountId(GetToAccountListExcludedByAccountIdRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.GetToAccountListExcludedByAccountIdPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> DepositAmount(DepositAmountRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.DepositAmountPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> CashWithdraw(CashWithdrawRequestObject requestObject, CancellationToken cancellationToken = default) 
        { 
            var request = CreatePostRequest(requestObject, EndpointPaths.EndpointPaths.CashWithdrawPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }

        public async Task<HttpResponseMessage> GetDashBoardInitialLoad(CancellationToken cancellationToken = default) 
        { 
            var request = CreateGetRequest(EndpointPaths.EndpointPaths.GetDashBoardInitialLoadPath);
            return await SendAsync(request, cancellationToken).ConfigureAwait(false);
        }
    }
}
