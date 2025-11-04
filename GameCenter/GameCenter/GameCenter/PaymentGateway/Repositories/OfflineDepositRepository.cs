using System;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Helpers;

namespace IConnectix.GameCenter.Repositories
{
    public class OfflineDepositRepository : IOfflineDepositRepository
    {
        private int _retryCount = 0;
        private const string CacheVerificationCode = "_VerificationCode";
        private const int RetryTimes = 3;

        public Result SaveDeposit(Deposit deposit)
        {
            using (var c = new GameCenterDBContext())
            {
                c.Deposits.Attach(deposit);
                c.Deposits.Add(deposit);

                var errors = c.Entry(deposit).GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                c.SaveChanges();
                return Result.ReturnSuccess();
            }
        }

        public List<DepositMethod> GetDepositMethods()
        {
            using (var c = new GameCenterDBContext())
            {
                return c.DepositMethods.Where(x=>x.EnableInFrontEnd).ToList();
            }
        }

        public List<Bank> GetBanks(string currencyCode)
        {
            using (var c = new GameCenterDBContext())
            {
                return c.Banks.ToList();
            }
        }

        public List<DepositBankAccount> GetDepositBankAccounts()
        {
            using (new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
            {
                using (var c = new GameCenterDBContext())
                {
                    return c.DepositBankAccounts.Include("Bank").ToList();
                }
            }
        }


        public List<DepositBankAccount> GetDepositBankAccounts(int memberId, string siteName)
        {
            using (new TransactionScope(
                TransactionScopeOption.Required,
                new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
            {
                using (var con = new GameCenterDBContext())
                {
                    var preSetBankAcount = (from a in con.Members.Where(x => x.Tags.Any())
                                            from g in con.Tags.Where(x => x.Members.Contains(a) && x.SitePaymentAccountOptions.Any())
                                            from c in con.SitePaymentAccountOptions.Where(x => x.Tags.Contains(g))
                                            join d in con.PaymentAccounts on c.PaymentAccountID equals d.ID
                                            join e in con.DepositAccounts.Where(x => x.DepositBankAccounts.Any()) on d.Name equals e.Name
                                            from f in con.DepositBankAccounts.Where(x => x.DepositAccounts.Contains(e))
                                            join b in con.Banks on f.BankCode equals b.Code
                                            where a.ID == memberId
                                                  && a.SiteName.ToLower() == siteName.ToLower()
                                                  && c.PaymentTypeCode.ToLower() == "fundin"
                                                  && a.Active == true
                                                  && c.Active
                                                  && d.Active == true
                                                  && e.Active
                                                  && b.Active == true
                                            select new { f, b }).Take(1).ToList().Select(x => new DepositBankAccount
                        {
                            ID = x.f.ID,
                            AccountNumber = x.f.AccountNumber,
                            Description = x.f.Description,
                            Active = x.f.Active,
                            BankCode = x.f.BankCode,
                            CurrencyCode = x.f.CurrencyCode,
                            AccountName = x.f.AccountName,
                            Branch = x.f.Branch,
                            Province = x.f.Province,
                            BankNameNumber =
                                x.b.GetCultureName() + "|" + x.f.AccountName + "|" +
                                x.f.AccountNumber.Substring(x.f.AccountNumber.Length - 4)
                        }).ToList();

                    if (preSetBankAcount.Any())
                        return preSetBankAcount;

                    var defaultBankAccount = (from a in con.SitePaymentAccountOptions
                                              join b in con.PaymentAccounts on a.PaymentAccountID equals b.ID
                                              join c in con.DepositAccounts on b.Name equals c.Name
                                              from f in con.DepositBankAccounts.Where(x => x.DepositAccounts.Contains(c))
                                              join e in con.Banks on f.BankCode equals e.Code
                                              //orderby a.IsDefault descending
                                              where a.SiteName.ToLower() == siteName.ToLower()
                                                    && a.PaymentTypeCode.ToLower() == "fundin"
                                                    && a.Active
                                                    && a.IsDefault
                                              select new { f, e }).Take(1).ToList().Select(x => new DepositBankAccount
                                              {
                                                  ID = x.f.ID,
                                                  AccountNumber = x.f.AccountNumber,
                                                  Description = x.f.Description,
                                                  Active = x.f.Active,
                                                  BankCode = x.f.BankCode,
                                                  CurrencyCode = x.f.CurrencyCode,
                                                  AccountName = x.f.AccountName,
                                                  Branch = x.f.Branch,
                                                  Province = x.f.Province,
                                                  BankNameNumber =
                                                      x.e.GetCultureName() + "|" + x.f.AccountName + "|" +
                                                      x.f.AccountNumber.Substring(x.f.AccountNumber.Length - 4)
                                              }).ToList();

                    return defaultBankAccount;
                }
            }
        }

        public bool IsVerificationCodeExist(int memberId, int paymentBankAccountId, decimal amount, string verificationCode)
        {
            DateTime todayUtcDate = DateTime.UtcNow.Date;

            using (new TransactionScope(TransactionScopeOption.Required, new TransactionOptions { IsolationLevel = IsolationLevel.ReadUncommitted }))
            {
                using (var con = new GameCenterDBContext())
                {
                    return con.Deposits.Any(
                        x => x.DepositBankAccountID == paymentBankAccountId
                             && x.Amount == amount
                             && x.MemberID == memberId
                             && x.CreatedDate >= todayUtcDate
                             && x.VerificationCode == verificationCode);
                }
            }
        }

        private string GenerateVerificationCode()
        {
            var random = new Random();
            const string chars = "abcdefghijklmnopqrstuvwxyz0123456789";//ABCDEFGHIJKLMNOPQRSTUVWXYZ
            return new string(
                        Enumerable.Repeat(chars, 8)
                            .Select(s => s[random.Next(s.Length)])
                            .ToArray());
        }

        public string GetVerificationCode(Member member, int paymentBankAccountId, decimal amount)
        {
            try
            {
                if (member == null)
                    return string.Empty;

                if (paymentBankAccountId <= 0)
                    return string.Empty;

                if (amount <= 0)
                    return string.Empty;

                var verificationCode = string.Empty;
                var memberVerificationCode = new List<string>();
                var uniqueCache = member.ID + CacheVerificationCode;

                while (_retryCount <= RetryTimes)
                {
                    verificationCode = GenerateVerificationCode();

                    if (CacheHelper.Exists(uniqueCache))
                        memberVerificationCode = CacheHelper.Get<List<string>>(uniqueCache);

                    if (memberVerificationCode != null && memberVerificationCode.Contains(verificationCode))
                    {
                        _retryCount++;
                        continue;
                    }

                    memberVerificationCode.Add(verificationCode);
                    CacheHelper.Save(uniqueCache, memberVerificationCode);

                    bool isExistCode = IsVerificationCodeExist(member.ID, paymentBankAccountId, amount, verificationCode);

                    if (!isExistCode)
                        break;

                    _retryCount++;
                }

                if (_retryCount == RetryTimes)
                    return string.Empty;

                return verificationCode;
            }
            catch (Exception ex)
            {
                ex.LogIt();
                return string.Empty;
            }
            finally
            {
                _retryCount = 0;
            }
        }
    }
}
