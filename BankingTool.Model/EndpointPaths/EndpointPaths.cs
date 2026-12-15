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

        // Budget
        public static readonly string CreateBudgetAccountPath = "/api/Budget/CreateBudgetAccount";
        public static readonly string GetBudgetListPath = "/api/Budget/GetBudgetList";
        public static readonly string GetBudgetTransactionListPath = "/api/Budget/GetBudgetTransactionList";
        public static readonly string GetBudgetNotificationListPath = "/api/Budget/GetBudgetNotificationList";
        public static readonly string AcceptBudgetTransactionPath = "/api/Budget/AcceptBudgetTransaction";
        public static readonly string RejectBudgetTransactionPath = "/api/Budget/RejectBudgetTransaction";
        public static readonly string ChangeBudgetAccountStatusPath = "/api/Budget/ChangeBudgetAccountStatus";
        public static readonly string GetBudgetDropdownListPath = "/api/Budget/GetBudgetDropdownList";
        public static readonly string GetToBudgetDropdownListAndBalanceOfBudgetAccountPath = "/api/Budget/GetToBudgetDropdownListAndBalanceOfBudgetAccount";
        public static readonly string SaveBudgetTransactionPath = "/api/Budget/SaveBudgetTransaction";

        // BudgetPlanner
        public static readonly string CreateBudgetPlannerPath = "/api/BudgetPlanner/CreateBudgetPlanner";
        public static readonly string UpdateBudgetPlannerPath = "/api/BudgetPlanner/UpdateBudgetPlanner";
        public static readonly string DeleteBudgetPlannerPath = "/api/BudgetPlanner/DeleteBudgetPlanner";
        public static readonly string GetBudgetPlannerListPath = "/api/BudgetPlanner/GetBudgetPlannerList";
        public static readonly string GetBudgetPlannerDetailPath = "/api/BudgetPlanner/GetBudgetPlannerDetail";

        // BulkTransaction
        public static readonly string BulkTransactionPath = "/api/BulkTransaction/BulkTransaction";
        public static readonly string GetBulkTransactionInitialLoadPath = "/api/BulkTransaction/GetBulkTransactionInitialLoad";

        // Calendar
        public static readonly string GetCalendarEventListPath = "/api/Calender/GetCalendarEventList";
        public static readonly string AddEventPath = "/api/Calender/AddEvent";

        // Note
        public static readonly string GetAllNotesPath = "/api/Note/GetAllNotes";
        public static readonly string SaveNotePath = "/api/Note/SaveNote";
        public static readonly string DeleteNotePath = "/api/Note/DeleteNote";

        // CreditCard
        public static readonly string GetCreditCardDashboardInitialLoadPath = "/api/CreditCard/GetCreditCardDashboardInitialLoad";
        public static readonly string GetCustomerCreditCardsPath = "/api/CreditCard/GetCustomerCreditCards";
        public static readonly string ApplyCreditCardPath = "/api/CreditCard/ApplyCreditCard";
        public static readonly string GetCardDetailsPath = "/api/CreditCard/GetCardDetails";
        public static readonly string UpdateCardLimitPath = "/api/CreditCard/UpdateCardLimit";
        public static readonly string CloseCreditCardPath = "/api/CreditCard/CloseCreditCard";
        public static readonly string BlockCreditCardPath = "/api/CreditCard/BlockCreditCard";
        public static readonly string UnblockCreditCardPath = "/api/CreditCard/UnblockCreditCard";
        public static readonly string RecordTransactionPath = "/api/CreditCard/RecordTransaction";
        public static readonly string ProcessPaymentPath = "/api/CreditCard/ProcessPayment";
        public static readonly string GetTransactionHistoryPath = "/api/CreditCard/GetTransactionHistory";
        public static readonly string GetStatementHistoryPath = "/api/CreditCard/GetStatementHistory";
        public static readonly string GetStatementWithDetailsPath = "/api/CreditCard/GetStatementWithDetails";

        // MutualFunds
        public static readonly string GetAllMutualFundsPath = "/api/MutualFunds/GetAllMutualFunds";
        public static readonly string GetUserInvestmentProfilePath = "/api/MutualFunds/GetUserInvestmentProfile";
        public static readonly string GetAllMutualFundsInDBPath = "/api/MutualFunds/GetAllMutualFundsInDB";
        public static readonly string GetAllUserInvestmentPath = "/api/MutualFunds/GetAllUserInvestment";
        public static readonly string SaveSchemesPath = "/api/MutualFunds/SaveSchemes";
        public static readonly string InsertUserInvestmentPath = "/api/MutualFunds/InsertUserInvestment";
        public static readonly string InsertDailyMutualFundValuePath = "/api/MutualFunds/InsertDailyMutualFundValue";

        // User
        public static readonly string LoginPath = "/api/User/Login";
        public static readonly string CreateTokenPath = "/api/User/CreateToken";
        public static readonly string GetUserInitialLoadPath = "/api/User/GetUserInitialLoad";
        public static readonly string GetCityDropDownListByStateIdPath = "/api/User/GetCityDropDownListByStateId";
        public static readonly string SaveUserPath = "/api/User/SaveUser";
        public static readonly string GetUserListPath = "/api/User/GetUserList";
        public static readonly string TestUserPath = "/api/User/Test";

        // Wallet
        public static readonly string GetWalletListPath = "/api/Wallet/GetWalletList";
        public static readonly string CreateWalletPath = "/api/Wallet/CreateWallet";
        public static readonly string GetWalletTransactionListPath = "/api/Wallet/GetWalletTransactionList";
        public static readonly string ChangeWalletStatusPath = "/api/Wallet/ChangeWalletStatus";
        public static readonly string DepositWalletAmountPath = "/api/Wallet/DepositWalletAmount";
        public static readonly string GetWalletDepositInitialLoadPath = "/api/Wallet/GetWalletDepositInitialLoad";
        public static readonly string GetWalletTransferInitialLoadPath = "/api/Wallet/GetWalletTransferInitialLoad";
        public static readonly string WalletTransferPath = "/api/Wallet/WalletTransfer";
        public static readonly string GetWalletBalancePath = "/api/Wallet/GetWalletBalance";
    }
}
