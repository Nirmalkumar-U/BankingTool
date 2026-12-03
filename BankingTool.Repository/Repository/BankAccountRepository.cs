using FinFlow.Repository.Constants;
using FinFlow.Repository.DataContext;
using FinFlow.Repository.IRepository;
using FinPilot.Library;
using FinPilot.Library.Dto.BaseDto;
using FinPilot.Library.Dto.InternalDto;
using FinPilot.Library.Dto.Response;
using FinPilot.Library.Dto.ResponseDto;
using FinPilot.Library.Dto.SPDto;
using FinPilot.Library.Enums;
using FinPilot.Library.Model;
using Microsoft.EntityFrameworkCore;

namespace FinFlow.Repository.Repository
{
    public class BankAccountRepository(DataContext.DataContext dataContext) : EntityRepository<Account>(dataContext), IBankAccountRepository
    {
        public async Task<List<DropDownDto>> GetBankDetailsDropDown()
        {
            return await dataContext.Bank.Select(z => new DropDownDto
            {
                Key = z.BankId,
                Value = z.BankAbbrivation + " | " + z.BankName,
            }).OrderBy(x => x.Value).ToListAsync();
        }
        public async Task<List<DropDownDto>> GetBankDetailsDropDownWithoutCustomerAndAccountType(int customerId, int accountTypeId)
        {
            var aa = await (from a in dataContext.Account.AsNoTracking()
                            where a.CustomerId == customerId && a.AccountTypeId == accountTypeId && a.IsDeleted == false
                            select a.BankId).ToListAsync();

            return await dataContext.Bank.Where(x => !aa.Contains(x.BankId)).Select(z => new DropDownDto
            {
                Key = z.BankId,
                Value = z.BankAbbrivation + " | " + z.BankName,
            }).OrderBy(x => x.Value).ToListAsync();
        }
        public async Task<List<DropDownDto>> GetAccountTypeDropDown()
        {
            return await dataContext.CodeValue.Where(x => x.TypeCode == CodeValueTypeCode.AccountType && x.InUse).OrderBy(s => s.Sequence)
                .Select(z => new DropDownDto
                {
                    Key = z.CodeValueId,
                    Value = z.CodeValue1,
                }).ToListAsync();
        }
        public async Task<bool> IsCustomerHasCreditCardInThatBank(int customerId, int bankId)
        {
            return await (from a in dataContext.Account.AsNoTracking()
                          join c in dataContext.Card.AsNoTracking() on a.AccountId equals c.AccountId
                          where a.CustomerId == customerId && a.BankId == bankId && c.CardType == CardTypeEnum.CreditCard.EnumToString() && a.IsDeleted == false
                          select c).AnyAsync();
        }
        public async Task<List<DropDownDto>> GetAllActiveCustomerDropDown()
        {
            return await (from c in dataContext.Customer.AsNoTracking()
                          join u in dataContext.Users.AsNoTracking() on c.UserId equals u.UserId
                          where u.IsActive
                          select new DropDownDto
                          {
                              Key = c.CustomerId,
                              Value = u.FirstName + " " + u.LastName,
                          }).ToListAsync();
        }
        public async Task<Account> GetLastAccount()
        {
            if (dataContext.Account.Any())
                return await dataContext.Account.OrderByDescending(a => a.AccountId).FirstOrDefaultAsync();
            return null;
        }
        public async Task<Card> GetLastCard(CardTypeEnum cardType)
        {
            if (dataContext.Card.Any())
                return await dataContext.Card.Where(x => x.CardType == cardType.EnumToString()).OrderByDescending(z => z.CardId).FirstOrDefaultAsync();
            return null;
        }
        public async Task<bool> IsAnyAccountForThisCustomer(int customerId)
        {
            return await dataContext.Account.AnyAsync(x => x.CustomerId == customerId && x.IsDeleted == false);
        }
        public async Task<Customer> GetCustomerByCustomerId(int customerId)
        {
            return await dataContext.Customer.FirstOrDefaultAsync(x => x.CustomerId == customerId);
        }
        public async Task<List<GetTransactionsListResponseTransactionList>> GetTransactionByAccountId(int accountId, TransactionTagEnum? TransactionTag,
            DateTime? TransactionFromDate, DateTime? TransactionToDate, int? SenderAccountId, int? ReceiverAccountId, TransactionCategoryEnum? TransactionCategory)
        {
            var sql = "EXEC GetAccountTransactions @AccountId, @TransactionTag, @TransactionFromDate, @TransactionToDate, @SenderAccountId, @ReceiverAccountId, @TransactionCategory";
            var parameters = new[]
                            {
                                new Microsoft.Data.SqlClient.SqlParameter("@AccountId", accountId.ToString()),
                                new Microsoft.Data.SqlClient.SqlParameter("@TransactionTag", TransactionTag?.EnumToString() ?? ""),
                                new Microsoft.Data.SqlClient.SqlParameter("@TransactionFromDate", TransactionFromDate != null ? TransactionFromDate.Value.Date : ""),
                                new Microsoft.Data.SqlClient.SqlParameter("@TransactionToDate", TransactionToDate != null ? TransactionToDate.Value.Date : ""),
                                new Microsoft.Data.SqlClient.SqlParameter("@SenderAccountId", SenderAccountId != null ? SenderAccountId.ToString() : ""),
                                new Microsoft.Data.SqlClient.SqlParameter("@ReceiverAccountId",ReceiverAccountId != null ? ReceiverAccountId.ToString() : ""),
                                new Microsoft.Data.SqlClient.SqlParameter("@TransactionCategory",TransactionCategory?.EnumToString() ?? "")
                            };

            var transactions = await dataContext.Set<GetTransactionsListResponseTransactionList>()
                    .FromSqlRaw(sql, parameters)
                    .ToListAsync();

            return transactions;
        }
        public async Task<List<GetSenderAccount>> GetSenderAccountDropdown(int accountId)
        {
            var sql = "EXEC GetSenderAccount @AccountId";
            var parameters = new[]
                            {
                                new Microsoft.Data.SqlClient.SqlParameter("@AccountId", accountId.ToString())
                            };

            var transactions = await dataContext.Set<GetSenderAccount>()
                .FromSqlRaw(sql, parameters)
                .ToListAsync();

            return transactions;
        }
        public async Task<List<GetReceiverAccount>> GetReceiverAccountDropdown(int accountId)
        {
            var sql = "EXEC GetReceiverAccount @AccountId";
            var parameters = new[]
                            {
                                new Microsoft.Data.SqlClient.SqlParameter("@AccountId", accountId.ToString())
                            };

            var transactions = await dataContext.Set<GetReceiverAccount>()
                .FromSqlRaw(sql, parameters)
                .ToListAsync();

            return transactions;
        }
        public async Task<List<DropDownDto>> GetAllTransactionCategory()
        {
            return await dataContext.CodeValue.Where(x => x.InUse == true && x.TypeCode == CodeValueTypeCode.TransactionCategory)
                .Select(z => new DropDownDto
                {
                    Key = z.CodeValueId,
                    Value = z.CodeValue1
                }).ToListAsync();
        }
        public async Task<List<DropDownDto>> GetAllTransactionTag()
        {
            return await dataContext.CodeValue.Where(x => x.InUse == true && x.TypeCode == CodeValueTypeCode.TransactionTag)
                .Select(z => new DropDownDto
                {
                    Key = z.CodeValueId,
                    Value = z.CodeValue1,
                    CodeValue1 = z.CodeValue1.Replace(" ", "")
                }).ToListAsync();
        }
        public async Task<GetTransactionsListResponseAccountInfo> GetAccountInfo(int accountId, string accountType, string name, string bankName)
        {
            return await dataContext.Account.Where(x => x.AccountId == accountId).Select(z => new GetTransactionsListResponseAccountInfo
            {
                AccountId = accountId,
                AccountHolderName = name,
                AccountNumber = z.AccountNumber,
                AccountType = accountType,
                Balance = z.Balance,
                BankName = bankName
            }).FirstOrDefaultAsync();
        }
        public async Task<List<GetTransactionsListResponseCardInfo>> GetCardInfoByAccountId(int accountId, string name, string bankName)
        {
            return await dataContext.Card.Where(x => x.AccountId == accountId).Select(z => new GetTransactionsListResponseCardInfo
            {
                BankName = bankName,
                BalanceLimit = z.CardType == CardTypeEnum.CreditCard.EnumToString() ? z.CardLimit : null,
                CardType = z.CardType.CardTypeStringToEnum(),
                CardNumber = z.CardNumber,
                CVV = z.CVV,
                ExpirationDate = z.ExpireDate,
                HolderName = name
            }).ToListAsync();
        }
        public async Task<(int, string, string, string)> GetAccountIdByBankIdAndAccountTypeAndCustomerId(int bankId, int accountTypeId, int customerId)
        {
            var accType = await dataContext.CodeValue.FirstOrDefaultAsync(x => x.CodeValueId == accountTypeId);
            var account = await dataContext.Account.FirstOrDefaultAsync(x => x.BankId == bankId && x.AccountTypeId == accType.CodeValueId && x.CustomerId == customerId && x.IsDeleted == false);
            var name = await (from u in dataContext.Users.AsNoTracking()
                              join c in dataContext.Customer.AsNoTracking() on u.UserId equals c.UserId
                              where c.CustomerId == customerId
                              select u).FirstOrDefaultAsync();
            var bankName = await dataContext.Bank.FirstOrDefaultAsync(x => x.BankId == bankId);
            return (account.AccountId, name.FirstName + " " + name.LastName, bankName.BankName, accType.CodeValue1);
        }
        public async Task<List<DropDownDto>> GetBankDropDownListByCustomerId()
        {
            return await (from a in dataContext.Account.AsNoTracking()
                          join b in dataContext.Bank.AsNoTracking() on a.BankId equals b.BankId
                          where a.CustomerId == dataContext.CustomerId && a.IsDeleted == false
                          select new DropDownDto
                          {
                              Key = b.BankId,
                              Value = b.BankName
                          }).ToListAsync();
        }
        public async Task<List<DropDownDto>> GetAccountTypeDropDownListByCustomerIdAndBankId(int customerId, int BankId)
        {
            return await (from a in dataContext.Account.AsNoTracking()
                          join cv in dataContext.CodeValue.AsNoTracking() on a.AccountTypeId equals cv.CodeValueId
                          where a.CustomerId == customerId && a.BankId == BankId && a.IsDeleted == false
                          select new DropDownDto
                          {
                              Key = cv.CodeValueId,
                              Value = cv.CodeValue1
                          }).ToListAsync();
        }
        public async Task<List<DropDownDto>> GetAllAccountList()
        {
            return await (from a in dataContext.Account
                          join c in dataContext.Customer on a.CustomerId equals c.CustomerId
                          join u in dataContext.Users on c.UserId equals u.UserId
                          join b in dataContext.Bank on a.BankId equals b.BankId
                          join cv in dataContext.CodeValue on a.AccountTypeId equals cv.CodeValueId
                          where a.AccountStatus == AccountStatusEnum.Active.EnumToString() && a.IsDeleted == false && u.IsDeleted == false
                          select new DropDownDto
                          {
                              Key = a.AccountId,
                              Value = u.FirstName + "/" + b.BankAbbrivation + "/" + a.AccountNumber.Substring(0, 4) + "/" + cv.CodeValue1
                          }).ToListAsync();
        }
        public async Task<List<DropDownDto>> GetFromAccountListByCustomerId()
        {
            return await (from a in dataContext.Account
                          join c in dataContext.Customer on a.CustomerId equals c.CustomerId
                          join u in dataContext.Users on c.UserId equals u.UserId
                          join b in dataContext.Bank on a.BankId equals b.BankId
                          join cv in dataContext.CodeValue on a.AccountTypeId equals cv.CodeValueId
                          where a.CustomerId == dataContext.CustomerId && a.AccountStatus == AccountStatusEnum.Active.EnumToString() && a.IsDeleted == false && u.IsDeleted == false
                          select new DropDownDto
                          {
                              Key = a.AccountId,
                              Value = b.BankAbbrivation + "/" + a.AccountNumber.Substring(0, 4) + "/" + cv.CodeValue1
                          }).ToListAsync();
        }
        public async Task<List<DropDownDto>> GetToAccountListExcludedByAccountId(int accountId)
        {
            return await (from a in dataContext.Account
                          join c in dataContext.Customer on a.CustomerId equals c.CustomerId
                          join u in dataContext.Users on c.UserId equals u.UserId
                          join b in dataContext.Bank on a.BankId equals b.BankId
                          join cv in dataContext.CodeValue on a.AccountTypeId equals cv.CodeValueId
                          where a.CustomerId == dataContext.CustomerId && a.AccountId != accountId && a.AccountStatus == AccountStatusEnum.Active.EnumToString() && a.IsDeleted == false && u.IsDeleted == false
                          select new DropDownDto
                          {
                              Key = a.AccountId,
                              Value = b.BankAbbrivation + "/" + a.AccountNumber.Substring(0, 4) + "/" + cv.CodeValue1
                          }).ToListAsync();
        }
        public async Task<List<DropDownDto>> GetToAccountListOnWithoutCustomerId()
        {
            return await (from a in dataContext.Account
                          join c in dataContext.Customer on a.CustomerId equals c.CustomerId
                          join u in dataContext.Users on c.UserId equals u.UserId
                          join b in dataContext.Bank on a.BankId equals b.BankId
                          join cv in dataContext.CodeValue on a.AccountTypeId equals cv.CodeValueId
                          where a.CustomerId != dataContext.CustomerId && a.AccountStatus == AccountStatusEnum.Active.EnumToString() && a.IsDeleted == false && u.IsDeleted == false
                          select new DropDownDto
                          {
                              Key = a.AccountId,
                              Value = u.FirstName + "/" + b.BankAbbrivation + "/" + a.AccountNumber.Substring(a.AccountNumber.Length - 4) + "/" + cv.CodeValue1
                          }).ToListAsync();
        }
        public async Task<decimal> GetAccountBalance(int accountId)
        {
            return await (from a in dataContext.Account
                          where a.AccountId == accountId && a.AccountStatus == AccountStatusEnum.Active.EnumToString()
                          select a.Balance).FirstOrDefaultAsync();
        }
        public async Task<CreditScore> GetCreditScoreOfCustomer(int customerId)
        {
            return await (from cs in dataContext.CreditScore
                          where cs.CustomerId == customerId
                          select cs).FirstOrDefaultAsync();
        }
        public bool CreateAccount(Account account, Transaction transaction, TransactionDetail transactionDetail, Card debitCard, Card creditCard, CreditScore creditScore, Customer customer,
            bool CustomerWantCreditCard, bool IsAnyAccountForThisCustomer, bool IsUpdatePrimaryAccount)
        {
            using var sqlTransaction = dataContext.Database.BeginTransaction();
            try
            {
                int? accountId = InsertAccount(account);
                int? transactionId = InsertTransaction(transaction);
                transactionDetail.AccountId = accountId.Value;
                transactionDetail.TransactionId = transactionId.Value;
                InsertTransactionDetail(transactionDetail);
                debitCard.AccountId = accountId.Value;
                InsertCard(debitCard);
                if (IsUpdatePrimaryAccount)
                {
                    UpdateCustomer(customer);
                }
                if (CustomerWantCreditCard)
                {
                    creditCard.AccountId = accountId.Value;
                    InsertCard(creditCard);
                }
                if (IsAnyAccountForThisCustomer)
                {
                    UpdateCreditScore(creditScore);
                }
                else
                {
                    InsertCreditScore(creditScore);
                }
                sqlTransaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                sqlTransaction.Rollback();
                return false;
            }
        }
        public bool TransferAmount(Account fromAccount, Account toAccount, Transaction transaction, TransactionDetail fromTransactionDetail,
            TransactionDetail toTransactionDetail, List<BudgetTransactionDto> budgetTransactions, BudgetNotification budgetNotification, bool isCustomerAsBudgetAccount)
        {
            using var sqlTransaction = dataContext.Database.BeginTransaction();
            try
            {
                UpdateAccount(fromAccount);
                UpdateAccount(toAccount);
                var transactionId = InsertTransaction(transaction);
                toTransactionDetail.TransactionId = transactionId.Value;
                fromTransactionDetail.TransactionId = transactionId.Value;
                InsertTransactionDetail(toTransactionDetail);
                InsertTransactionDetail(fromTransactionDetail);

                foreach (BudgetTransactionDto budget in budgetTransactions)
                {
                    UpdateBudgetAccount(budget.BudgetAccount);
                    var budgetTransactionId = InsertBudgetTransaction(budget.BudgetTransaction);
                    budget.BudgetTransactionDetail.BudgetTransactionId = budgetTransactionId.Value;
                    var budgetTransactionDetailId = InsertBudgetTransactionDetail(budget.BudgetTransactionDetail);
                }
                if (fromAccount.CustomerId != toAccount.CustomerId && isCustomerAsBudgetAccount)
                {
                    var budgetNotificationId = InsertBudgetNotification(budgetNotification);
                }
                sqlTransaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                sqlTransaction.Rollback();
                return false;
            }
        }
        public bool CashTransfer(Account account, Transaction transaction, TransactionDetail transactionDetail,
            bool isBudgetAccountAttached, List<BudgetTransactionDto> budgetTransactionDetail)
        {
            using var sqlTransaction = dataContext.Database.BeginTransaction();
            try
            {
                UpdateAccount(account);
                var transactionId = InsertTransaction(transaction);
                transactionDetail.TransactionId = transactionId.Value;
                InsertTransactionDetail(transactionDetail);
                if (isBudgetAccountAttached)
                {
                    foreach (var budgetAccount in budgetTransactionDetail)
                    {
                        UpdateBudgetAccount(budgetAccount.BudgetAccount);
                        var budgetTransactionId = InsertBudgetTransaction(budgetAccount.BudgetTransaction);
                        budgetAccount.BudgetTransactionDetail.BudgetTransactionId = budgetTransactionId.Value;
                        var budgetTransactionDetailId = InsertBudgetTransactionDetail(budgetAccount.BudgetTransactionDetail);
                    }
                }
                sqlTransaction.Commit();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                sqlTransaction.Rollback();
                return false;
            }
        }
        public bool SaveBudget(List<BudgetTransactionDto> budgetTransactionDetail)
        {
            var sqlTransaction = dataContext.Database.BeginTransaction();

            try
            {
                foreach (var budgetAccount in budgetTransactionDetail)
                {
                    UpdateBudgetAccount(budgetAccount.BudgetAccount);
                    var budgetTransactionId = InsertBudgetTransaction(budgetAccount.BudgetTransaction);
                    budgetAccount.BudgetTransactionDetail.BudgetTransactionId = budgetTransactionId.Value;
                    InsertBudgetTransactionDetail(budgetAccount.BudgetTransactionDetail);
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                sqlTransaction.Rollback();
                return false;
            }
        }
        public async Task<Account> GetAccount(int AccountId)
        {
            return await dataContext.Account.FirstOrDefaultAsync(x => x.AccountId == AccountId);
        }
        public async Task<Transaction> GetLastTransaction(int AccountId)
        {
            return await (from t in dataContext.Transaction
                          join td in dataContext.TransactionDetail on t.TransactionId equals td.TransactionId
                          where td.AccountId == AccountId
                          orderby t.TransactionTime descending
                          select t).FirstOrDefaultAsync();
        }
        public async Task<Transaction> GetTransaction(int TransactionId)
        {
            return await dataContext.Transaction.FirstOrDefaultAsync(x => x.TransactionId == TransactionId);
        }
        public async Task<List<DashBoardAccountList>> GetDashBoardInitialLoad()
        {
            var accountDetailList = await dataContext.Account
                .Include(c => c.Bank)
                .Where(z => z.CustomerId == dataContext.CustomerId && z.IsDeleted == false)
                .Select(x => new DashBoardAccountList
                {
                    BankName = x.Bank.BankAbbrivation,
                    AccountNumber = x.AccountNumber,
                    AccountType = dataContext.CodeValue.Where(v => v.CodeValueId == x.AccountTypeId).FirstOrDefault().CodeValue1,
                    Balance = x.Balance,
                    AccountId = x.AccountId
                }).ToListAsync();
            var budgetAccountList = await dataContext.BudgetAccount
                .Where(z => z.CustomerId == dataContext.CustomerId && z.BudgetStatus == "Active")
                .Select(x => new DashBoardAccountList
                {
                    BankName = x.BudgetName,
                    AccountNumber = x.BudgetNumber,
                    AccountType = "Budget Account",
                    Balance = x.Balance,
                    AccountId = x.BudgetAccountId
                }).ToListAsync();
            
            var creditCardList = await (from cc in dataContext.CreditCard
                                        join a in dataContext.Account on cc.AccountId equals a.AccountId
                                        join b in dataContext.Bank on a.BankId equals b.BankId
                                        where a.CustomerId == dataContext.CustomerId// && a.IsDeleted != false
                                        select new DashBoardAccountList
                                        {
                                            BankName = b.BankAbbrivation + " | " + cc.CardType,
                                            AccountNumber = cc.CardNumber,
                                            AccountType = "Credit Card",
                                            Balance = cc.LimitUsed,
                                            AccountId = cc.CreditCardId 
                                        }).ToListAsync();

            //accountDetailList.Any(a => a.AccountId == z.AccountId)
            var walletAccountList = await dataContext.WalletAccount
                .Where(z => z.CustomerId == dataContext.CustomerId && z.WalletStatus == "Active")
                .Select(x => new DashBoardAccountList
                {
                    BankName = x.WalletName,
                    AccountNumber = x.WalletNumber,
                    AccountType = "Wallet Account",
                    Balance = x.Balance,
                    AccountId = x.WalletAccountId
                }).ToListAsync();
            return [.. accountDetailList, ..creditCardList,.. budgetAccountList, .. walletAccountList];
        }
        #region Private
        public int? InsertAccount(Account account)
        {
            account.CreatedBy = dataContext.UserEmail;
            account.CreatedDate = DateTime.Now;
            account.ModifiedBy = null;
            account.ModifiedDate = null;
            account.IsDeleted = false;
            var isInserted = Insert(account);
            return isInserted ? account.AccountId : null;
        }
        public void UpdateAccount(Account account)
        {
            account.ModifiedBy = dataContext.UserEmail;
            account.ModifiedDate = DateTime.Now;
            Update(account);
        }
        public int? InsertTransaction(Transaction transaction)
        {
            transaction.CreatedBy = dataContext.UserEmail;
            transaction.CreatedDate = DateTime.Now;
            transaction.ModifiedBy = null;
            transaction.ModifiedDate = null;
            transaction.IsDeleted = false;
            var isInserted = Insert(transaction);
            return isInserted ? transaction.TransactionId : null;
        }
        public void InsertTransactionDetail(TransactionDetail transactionDetail)
        {
            var isInserted = Insert(transactionDetail);
        }
        public int? InsertCard(Card card)
        {
            card.CreatedBy = dataContext.UserEmail;
            card.CreatedDate = DateTime.Now;
            card.ModifiedBy = null;
            card.ModifiedDate = null;
            card.IsDeleted = false;
            var isInserted = Insert(card, true);
            return isInserted ? card.CardId : null;
        }
        public int? InsertCreditScore(CreditScore creditScore)
        {
            creditScore.CreatedBy = dataContext.UserEmail;
            creditScore.CreatedDate = DateTime.Now;
            creditScore.ModifiedBy = null;
            creditScore.ModifiedDate = null;
            creditScore.IsDeleted = false;
            var isInserted = Insert(creditScore);
            return isInserted ? creditScore.CreditScoreId : null;
        }
        public void UpdateCreditScore(CreditScore creditScore)
        {
            creditScore.ModifiedBy = dataContext.UserEmail;
            creditScore.ModifiedDate = DateTime.Now;
            Update(creditScore);
        }
        public void UpdateCustomer(Customer customer)
        {
            customer.ModifiedBy = dataContext.UserEmail;
            customer.ModifiedDate = DateTime.Now;
            Update(customer);
        }
        public void UpdateBudgetAccount(BudgetAccount model)
        {
            model.ModifiedBy = dataContext.UserEmail;
            model.ModifiedDate = DateTime.Now;
            Update(model);
        }
        public int? InsertBudgetTransaction(BudgetTransaction model)
        {
            model.CreatedBy = dataContext.UserEmail;
            model.CreatedDate = DateTime.Now;
            model.ModifiedBy = null;
            model.ModifiedDate = null;
            model.IsDeleted = false;
            var isInserted = Insert(model);
            return isInserted ? model.BudgetTransactionId : null;
        }
        public int? InsertBudgetTransactionDetail(BudgetTransactionDetail model)
        {
            var isInserted = Insert(model);
            return isInserted ? model.BudgetTransactionDetailId : null;
        }
        public int? InsertBudgetNotification(BudgetNotification model)
        {
            model.CreatedBy = dataContext.UserEmail;
            model.CreatedDate = DateTime.Now;
            model.ModifiedBy = null;
            model.ModifiedDate = null;
            model.IsDeleted = false;
            var isInserted = Insert(model);
            return isInserted ? model.BudgetNotificationId : null;
        }
        #endregion Private
    }
}
