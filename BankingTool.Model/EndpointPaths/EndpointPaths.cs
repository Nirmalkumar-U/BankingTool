namespace FinPilot.Library.EndpointPaths
{
    public static class EndpointPaths
    {
        // BankAccount
        public static readonly string GetCreateAccountInitialLoadPath = "/api/BankAccount/GetCreateAccountInitialLoad";
        public static readonly string CreateAccountPath = "/api/BankAccount/CreateAccount";
        public static readonly string GetBankDetailsWithoutCustomerAndAccountTypePath = "/api/BankAccount/GetBankDetailsWithoutCustomerAndAccountType";
        public static readonly string IsCustomerHasCreditCardInThatBankPath = "/api/BankAccount/IsCustomerHasCreditCardInThatBank";
        public static readonly string TransactionsListForCustomerPath = "/api/BankAccount/TransactionsListForCustomer";
        public static readonly string TransactionListPath = "/api/BankAccount/TransactionList";
        public static readonly string BankDropDownListPath = "/api/BankAccount/BankDropDownList";
        public static readonly string GetAccountTypeDropDownListByCustomerIdAndBankIdPath = "/api/BankAccount/GetAccountTypeDropDownListByCustomerIdAndBankId";
        public static readonly string GetTransferAmountInitialLoadPath = "/api/BankAccount/GetTransferAmountInitialLoad";
        public static readonly string GetCustomerAccountsForCreditCardPath = "/api/BankAccount/GetCustomerAccountsForCreditCard";
        public static readonly string GetAccountBalancePath = "/api/BankAccount/GetAccountBalance";
        public static readonly string TransferAmountPath = "/api/BankAccount/TransferAmount";
        public static readonly string GetSelfTransferInitialLoadPath = "/api/BankAccount/GetSelfTransferInitialLoad";
        public static readonly string GetToAccountListExcludedByAccountIdPath = "/api/BankAccount/GetToAccountListExcludedByAccountId";
        public static readonly string DepositAmountPath = "/api/BankAccount/DepositAmount";
        public static readonly string CashWithdrawPath = "/api/BankAccount/CashWithdraw";
        public static readonly string GetDashBoardInitialLoadPath = "/api/BankAccount/GetDashBoardInitialLoad";

        // Wallet
        public static readonly string GetWalletListPath = "/api/Wallet/GetWalletList";
    }
}
