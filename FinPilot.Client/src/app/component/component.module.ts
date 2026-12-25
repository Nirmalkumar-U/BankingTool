import { CommonModule } from '@angular/common';
import { provideHttpClient, withInterceptorsFromDi, withXhr } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { RouterModule, Routes } from '@angular/router';
import { FullCalendarModule } from '@fullcalendar/angular';
import { AppPaths, PageTitle } from '../constant/constant';
import { SharedModule } from '../core/component/shared.module';
import { AccountNotificationResolver } from '../core/resolver/account-notification.resolver';
import { AccountStatementReportResolver } from '../core/resolver/account-statement-report.resolver';
import { AddEditUserResolver } from '../core/resolver/add-edit-user.resolver';
import { BudgetListResolver } from '../core/resolver/budget-list.resolver';
import { BudgetPlannerListResolver } from '../core/resolver/budget-planner-list.resolver';
import { BudgetNotificationResolver } from '../core/resolver/budget-notification.resolver';
import { BudgetStatementReportResolver } from '../core/resolver/budget-statement-report.resolver';
import { BudgetTransactionListResolver } from '../core/resolver/budget-transaction-list.resolver';
import { BudgetTransferResolver } from '../core/resolver/budget-transfer.resolver';
import { CashWithdrawResolver } from '../core/resolver/cash-withdraw.resolver';
import { CreateAccountResolver } from '../core/resolver/create-account.resolver';
import { HomeResolver } from '../core/resolver/home.resolver';
import { SelfTransferResolver } from '../core/resolver/self-transfer.resolver';
import { TransactionListResolver } from '../core/resolver/transaction-list.resolver';
import { TransferAmountResolver } from '../core/resolver/transfer-amount.resolver';
import { UserListResolver } from '../core/resolver/user-list.resolver';
import { AccountNotificationComponent } from './account-notification/account-notification.component';
import { AccountStatementReportComponent } from './account-statement-report/account-statement-report.component';
import { AddEditRoleComponent } from './add-edit-role/add-edit-role.component';
import { AddEditUserComponent } from './add-edit-user/add-edit-user.component';
import { BudgetListComponent } from './budget-list/budget-list.component';
import { BudgetNotificationComponent } from './budget-notification/budget-notification.component';
import { BudgetStatementReportComponent } from './budget-statement-report/budget-statement-report.component';
import { BudgetTransactionListComponent } from './budget-transaction-list/budget-transaction-list.component';
import { BudgetTransferComponent } from './budget-transfer/budget-transfer.component';
import { CalenderComponent } from './calender/calender.component';
import { CashWithdrawComponent } from './cash-withdraw/cash-withdraw.component';
import { CreateAccountComponent } from './create-account/create-account.component';
import { CreateBudgetAccountComponent } from './create-budget-account/create-budget-account.component';
import { DepositAmountComponent } from './desposit-amount/deposit-amount.component';
import { HomeComponent } from './home/home.component';
import { LoginComponent } from './login/login.component';
import { RoleListComponent } from './role-list/role-list.component';
import { TransactionsListComponent } from './transactions-list/transactions-list.component';
import { TransferAmountComponent } from './transfer-amount/transfer-amount.component';
import { UserListComponent } from './user-list/user-list.component';
import { AddEventModalComponent } from './calender/add-event-modal/add-event-modal.component';
import { CreateWalletComponent } from './create-wallet/create-wallet.component';
import { WalletListComponent } from './wallet-list/wallet-list.component';
import { WalletTransferComponent } from './wallet-transfer/wallet-transfer.component';
import { DepositWalletComponent } from './deposit-wallet/deposit-wallet.component';
import { WalletTransactionListComponent } from './wallet-transaction-list/wallet-transaction-list.component';
import { WalletListResolver } from '../core/resolver/wallet-list.resolver';
import { WalletTransactionListResolver } from '../core/resolver/wallet-transaction-list.resolver';
import { WalletDepositResolver } from '../core/resolver/wallet-deposit.resolver';
import { WalletTransferResolver } from '../core/resolver/wallet-transfer.resolver';
import { BulkTransactionComponent } from './bulk-transaction/bulk-transaction.component';
import { BulkTransactionResolver } from '../core/resolver/bulk-transaction.resolver';
import { MutualFundsListComponent } from './mutual-funds/mutual-funds-list.component';
import { MutualFundsResolver } from '../core/resolver/mutual-funds.resolver';
import { InvestModalComponent } from './investment/invest-modal/invest-modal.component';
import { InvestmentComponent } from './investment/investment.component';
import { InvestmentResolver } from '../core/resolver/investment.resolver';
import { InvestmentProfileComponent } from './investment-profile/investment-profile.component';
import { InvestmentProfileResolver } from '../core/resolver/investment-profile.resolver';
import { BudgetPlannerListComponent } from './budget-planner-list/budget-planner-list.component';
import { BudgetPlannerFormComponent } from './budget-planner-form/budget-planner-form.component';
import { BudgetItemListComponent } from './budget-item-list/budget-item-list.component';
import { BudgetPlannerDetailComponent } from './budget-planner-detail/budget-planner-detail.component';
import { CreditCardApplicationComponent } from './credit-card-application/credit-card-application.component';
import { CreditCardDashboardComponent } from './credit-card-dashboard/credit-card-dashboard.component';
import { CreditCardTransactionHistoryComponent } from './credit-card-transaction-history/credit-card-transaction-history.component';
import { CreditCardPaymentComponent } from './credit-card-payment/credit-card-payment.component';
import { CreditCardStatementComponent } from './credit-card-statement/credit-card-statement.component';
import { CreditCardManagementComponent } from './credit-card-management/credit-card-management.component';

const routes: Routes = [
    {
        path: AppPaths.home,
        title: PageTitle.home,
        component: HomeComponent,
        resolve: { DataResolver: HomeResolver }
    },
    {
        path: AppPaths.login,
        title: PageTitle.login,
        component: LoginComponent
    },
    {
        path: AppPaths.addEditRole,
        title: PageTitle.addEditRole,
        component: AddEditRoleComponent,
    },
    {
        path: AppPaths.roleList,
        title: PageTitle.roleList,
        component: RoleListComponent
    },
    {
        path: AppPaths.addEditUser,
        title: PageTitle.addEditUser,
        component: AddEditUserComponent,
        resolve: { DataResolver: AddEditUserResolver },
    },
    {
        path: AppPaths.userList,
        title: PageTitle.userList,
        component: UserListComponent,
        resolve: { DataResolver: UserListResolver }
    },
    {
        path: AppPaths.createAccount,
        title: PageTitle.createAccount,
        component: CreateAccountComponent,
        resolve: { DataResolver: CreateAccountResolver },
    },
    {
        path: AppPaths.transactions,
        title: PageTitle.transactions,
        component: TransactionsListComponent,
        resolve: { DataResolver: TransactionListResolver }
    },
    {
        path: AppPaths.transfer,
        title: PageTitle.transfer,
        data: { reportName: PageTitle.transfer },
        component: TransferAmountComponent,
        resolve: { DataResolver: TransferAmountResolver }
    },
    {
        path: AppPaths.selfTransfer,
        title: PageTitle.selfTransfer,
        data: { reportName: PageTitle.selfTransfer },
        component: TransferAmountComponent,
        resolve: { DataResolver: SelfTransferResolver }
    },
    {
        path: AppPaths.depositAmount,
        title: PageTitle.depositAmount,
        component: DepositAmountComponent,
        resolve: { DataResolver: SelfTransferResolver }
    },
    {
        path: AppPaths.cashWithdraw,
        title: PageTitle.cashWithdraw,
        component: CashWithdrawComponent,
        resolve: { DataResolver: CashWithdrawResolver }
    },
    {
        path: AppPaths.createBudgetAccount,
        title: PageTitle.createBudgetAccount,
        component: CreateBudgetAccountComponent,
    },
    {
        path: AppPaths.budgetTransactionList,
        title: PageTitle.budgetTransactionList,
        component: BudgetTransactionListComponent,
        resolve: { DataResolver: BudgetTransactionListResolver }
    },
    {
        path: AppPaths.budgetNotification,
        title: PageTitle.budgetNotification,
        component: BudgetNotificationComponent,
        resolve: { DataResolver: BudgetNotificationResolver }
    },
    {
        path: AppPaths.accountNotification,
        title: PageTitle.accountNotification,
        component: AccountNotificationComponent,
        resolve: { DataResolver: AccountNotificationResolver }
    },
    {
        path: AppPaths.budgetStatementReport,
        title: PageTitle.budgetStatementReport,
        component: BudgetStatementReportComponent,
        resolve: { DataResolver: BudgetStatementReportResolver }
    },
    {
        path: AppPaths.accountStatementReport,
        title: PageTitle.accountStatementReport,
        component: AccountStatementReportComponent,
        resolve: { DataResolver: AccountStatementReportResolver }
    },
    {
        path: AppPaths.budgetList,
        title: PageTitle.budgetList,
        component: BudgetListComponent,
        resolve: { DataResolver: BudgetListResolver }
    },
    {
        path: AppPaths.budgetTransfer,
        title: PageTitle.budgetTransfer,
        component: BudgetTransferComponent,
        resolve: { DataResolver: BudgetTransferResolver }
    },
    {
        path: AppPaths.calender,
        title: PageTitle.calender,
        component: CalenderComponent
    },
    {
        path: AppPaths.createWallet,
        title: PageTitle.createWallet,
        component: CreateWalletComponent
    },
    {
        path: AppPaths.walletList,
        title: PageTitle.walletList,
        component: WalletListComponent,
        resolve: { DataResolver: WalletListResolver }
    },
    {
        path: AppPaths.walletDeposit,
        title: PageTitle.walletDeposit,
        component: DepositWalletComponent,
        resolve: { DataResolver: WalletDepositResolver }
    },
    {
        path: AppPaths.walletTransfer,
        title: PageTitle.walletTransfer,
        component: WalletTransferComponent,
        resolve: { DataResolver: WalletTransferResolver }
    },
    {
        path: AppPaths.walletTransactionList,
        title: PageTitle.walletTransactionList,
        component: WalletTransactionListComponent,
        resolve: { DataResolver: WalletTransactionListResolver }
    },
    {
        path: AppPaths.bulkTransaction,
        title: PageTitle.bulkTransaction,
        component: BulkTransactionComponent,
        resolve: { DataResolver: BulkTransactionResolver }
    },
    {
        path: AppPaths.mutualFundsList,
        title: PageTitle.mutualFundsList,
        component: MutualFundsListComponent,
        resolve: { DataResolver: MutualFundsResolver }
    },
    {
        path: AppPaths.investment,
        title: PageTitle.investment,
        component: InvestmentComponent,
        resolve: { DataResolver: InvestmentResolver }
    },
    {
        path: AppPaths.investmentProfile,
        title: PageTitle.investmentProfile,
        component: InvestmentProfileComponent,
        resolve: { DataResolver: InvestmentProfileResolver }
    },
    {
        path: AppPaths.budgetPlannerList,
        title: PageTitle.budgetPlannerList,
        component: BudgetPlannerListComponent,
        resolve: { DataResolver: BudgetPlannerListResolver }
    },
    {
        path: AppPaths.createBudgetPlanner,
        title: PageTitle.budgetPlannerForm,
        component: BudgetPlannerFormComponent
    },
    {
        path: AppPaths.editBudgetPlanner,
        title: PageTitle.budgetPlannerForm,
        component: BudgetPlannerFormComponent
    },
    {
        path: AppPaths.budgetPlannerDetail,
        title: PageTitle.budgetPlannerDetail,
        component: BudgetPlannerDetailComponent
    },
    {
        path: AppPaths.creditCardApplication,
        title: PageTitle.creditCardApplication,
        component: CreditCardApplicationComponent
    },
    {
        path: AppPaths.creditCardDashboard,
        title: PageTitle.creditCardDashboard,
        component: CreditCardDashboardComponent
    },
    {
        path: AppPaths.creditCardTransactions,
        title: PageTitle.creditCardTransactions,
        component: CreditCardTransactionHistoryComponent
    },
    {
        path: AppPaths.creditCardPayment,
        title: PageTitle.creditCardPayment,
        component: CreditCardPaymentComponent
    },
    {
        path: AppPaths.creditCardStatement,
        title: PageTitle.creditCardStatement,
        component: CreditCardStatementComponent
    },
    {
        path: AppPaths.creditCardManagement,
        title: PageTitle.creditCardManagement,
        component: CreditCardManagementComponent
    }
];
@NgModule({ declarations: [
        HomeComponent,
        LoginComponent,
        AddEditRoleComponent,
        RoleListComponent,
        AddEditUserComponent,
        UserListComponent,
        CreateAccountComponent,
        TransactionsListComponent,
        TransferAmountComponent,
        DepositAmountComponent,
        CashWithdrawComponent,
        CreateBudgetAccountComponent,
        BudgetTransactionListComponent,
        BudgetNotificationComponent,
        AccountNotificationComponent,
        AccountStatementReportComponent,
        BudgetStatementReportComponent,
        BudgetListComponent,
        BudgetTransferComponent,
        CalenderComponent,
        AddEventModalComponent,
        CreateWalletComponent,
        WalletListComponent,
        WalletTransferComponent,
        DepositWalletComponent,
        WalletTransactionListComponent,
        BulkTransactionComponent,
        MutualFundsListComponent,
        InvestModalComponent,
        InvestmentComponent,
        InvestmentProfileComponent,
        BudgetPlannerListComponent,
        BudgetPlannerFormComponent,
        BudgetItemListComponent,
        BudgetPlannerDetailComponent,
        CreditCardApplicationComponent,
        CreditCardDashboardComponent,
        CreditCardTransactionHistoryComponent,
        CreditCardPaymentComponent,
        CreditCardStatementComponent,
        CreditCardManagementComponent
    ], imports: [RouterModule.forChild(routes),
        CommonModule,
        FormsModule,
        ReactiveFormsModule,
        SharedModule,
        FullCalendarModule], providers: [provideHttpClient(withXhr(), withInterceptorsFromDi())] })
export class ComponentModule { }
