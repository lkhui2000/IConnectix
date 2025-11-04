using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Extensions;
using System.Data.Entity;
using System.Text.RegularExpressions;

namespace IConnectix.GameCenter.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        public Payment GetPayment(Guid? uid = null, long? id = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var payments = from p in db.Payments
                                   .Include(x => x.Member)
                                   .Include(x => x.PaymentStatus)
                                   .Include(x => x.PaymentType)
                                   .Include(x => x.Site)
                                   .Include(x => x.PaymentAccount)
                                   .Include(x => x.PaymentAccount.PaymentProvider)
                                   .Include(x => x.MemberBankAccount)
                                   .Include(x => x.MemberBankAccount.Bank)
                                   .Include(x => x.MemberBankAccount.Currency)
                                   .Include(x => x.Bank)
                                   .Include(x => x.Currency)
                               where (uid == null || p.UID == uid) && (id == null || p.ID == id)
                               select p;
                return payments.SingleOrDefault();
            }
        }

        public Result CreatePayment(Payment payment)
        {
            using (var db = new GameCenterDBContext())
            {
                db.Payments.Attach(payment);
                db.Payments.Add(payment);

                var errors = db.Entry(payment).GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();

                return Result.ReturnSuccess();
            };
        }

        public Result UpdatePayment(Payment payment)
        {
            using (var db = new GameCenterDBContext())
            {
                db.Payments.Attach(payment);
                var entry = db.Entry<Payment>(payment);
                entry.State = EntityState.Modified;

                var errors = entry.GetValidationResult();
                if (!errors.IsValid)
                    return new Result(errors.ValidationErrors.ToValidationResults());

                db.SaveChanges();

                return Result.ReturnSuccess();
            };
        }

        public bool IsValidSubmissionUID(Guid uid)
        {
            using (var db = new GameCenterDBContext())
            {
                var payments = from p in db.Payments
                               where p.UID == uid
                               select p;
                return payments.SingleOrDefault() != null;
            }
        }

        //public PaymentAccount GetSiteNextPaymentAccount(string siteName, bool fundIn = false)
        //{
        //    using (var db = new GameCenterDBContext())
        //    {
        //        var accounts = from a in db.PaymentAccounts
        //                           .Include(x => x.PaymentAccountFees)
        //                           .Include(x => x.PaymentProvider)
        //                           .Include(x => x.PaymentAccountBankCurrencies)
        //                       where a.Sites.Any(x => x.Name == siteName)
        //                       && ((fundIn && (a.SupportFundIn ?? false)) || (!fundIn && (a.SupportFundOut ?? false)))
        //                       select a;
        //        return accounts.FirstOrDefault();
                              
        //    }
        //}

        public PaymentAccount GetMemberFundInPaymentAccount(int memberID, string siteName, string currencyCode, decimal amount, string paymentProviderCode = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var accounts = from a in db.MemberPaymentAccountOptions
                                   .Include(x => x.PaymentAccount)
                                   .Include(x => x.PaymentAccount.Sites)
                                   .Include(x => x.PaymentAccount.PaymentProvider)
                                   .Include(x => x.PaymentAccount.PaymentAccountFees)
                                   .Include(x => x.PaymentAccount.PaymentAccountBankCurrencies)
                               where 1 == 1
                               && a.PaymentAccount.Sites.Any(x => x.Name == siteName)
                               && (paymentProviderCode == null || a.PaymentAccount.PaymentProviderCode == paymentProviderCode)
                               && a.PaymentTypeCode == "FundIn"
                               && a.MemberID == memberID
                               && a.SiteName == siteName
                               && (a.CurrencyCode == null || a.CurrencyCode == "" || a.CurrencyCode == currencyCode)
                               && a.AmountMin <= amount
                               && a.AmountMax > amount
                               orderby a.IsDefault ascending, a.CurrencyCode descending
                               select a;
                var option = accounts.FirstOrDefault();
                if (option != null)
                    return option.PaymentAccount;
                return null;
            }
        }

        public PaymentAccount GetMemberFundOutPaymentAccount(int memberID, string siteName, string currencyCode, decimal amount, string paymentProviderCode = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var accounts = from a in db.MemberPaymentAccountOptions
                                   .Include(x => x.PaymentAccount)
                                   .Include(x => x.PaymentAccount.Sites)
                                   .Include(x => x.PaymentAccount.PaymentProvider)
                                   .Include(x => x.PaymentAccount.PaymentAccountFees)
                                   .Include(x => x.PaymentAccount.PaymentAccountBankCurrencies)
                               where 1 == 1
                               && a.PaymentAccount.Sites.Any(x => x.Name == siteName)
                               && (paymentProviderCode == null || a.PaymentAccount.PaymentProviderCode == paymentProviderCode)
                               && a.PaymentTypeCode == "FundOut"
                               && a.MemberID == memberID
                               && a.SiteName == siteName
                               && (a.CurrencyCode == null || a.CurrencyCode == "" || a.CurrencyCode == currencyCode)
                               && a.AmountMin <= amount
                               && a.AmountMax > amount
                               orderby a.IsDefault ascending, a.CurrencyCode descending
                               select a;
                var option = accounts.FirstOrDefault();
                if(option!=null)
                    return option.PaymentAccount;
                return null;
            }
        }


        public ICollection<Bank> GetAvailableBanks(string siteName, string currency, bool fundIn = false, string paymentProviderCode = null /*params string[] paymentProviderCodes*/)
        {
            using (var db = new GameCenterDBContext())
            {
                var list = from s in db.Sites
                           from pa in s.PaymentAccounts
                           from ao in pa.MemberPaymentAccountOptions
                           from bc in pa.PaymentAccountBankCurrencies
                           where s.Name == siteName
                           && (paymentProviderCode == null || pa.PaymentProviderCode == paymentProviderCode)
                           //&& (paymentProviderCodes == null || (paymentProviderCodes.Count() > 0 && paymentProviderCodes.Any(z => z == pa.PaymentProviderCode)))
                           && (fundIn==true && ao.PaymentTypeCode == "FundIn") || (fundIn==false && ao.PaymentTypeCode == "FundOut")
                           && bc.CurrencyCode == currency
                           && ((fundIn == true && (pa.SupportFundIn ?? false)) || (fundIn == false && (pa.SupportFundOut ?? false)))
                           && (bc.Bank.Active ?? false) && (bc.Currency.Active ?? false)
                           group bc.Bank by bc.Bank.Code into b
                           select b.Key;
                
                var bb = from b in db.Banks
                         where list.Any(x => x == b.Code)
                         select b;

                return bb.ToList();
            }
            
        }

        /*
        public IQueryable<Payment> GetPayments(Member member)
        {
            using (var db = new GameCenterDBContext())
            {
                var payments = from p in db.Payments
                                   .Include(x => x.Member)
                                   .Include(x => x.PaymentStatus)
                                   .Include(x => x.PaymentType)
                                   .Include(x => x.Site)
                                   .Include(x => x.PaymentAccount)
                                   .Include(x => x.PaymentAccount.PaymentProvider)
                                   .Include(x => x.MemberBankAccount)
                                   .Include(x => x.Bank)
                                   .Include(x => x.Currency)
                               where p.MemberID == member.ID && p.SiteName == member.SiteName
                               select p;
                return payments.ToList().AsQueryable();
            }
        }*/

        private static readonly Regex splitter = new Regex(@"\s*,\s*");

        public ICollection<Payment> GetPayments(Member member, bool? fundIn, DateTime? fromDate, DateTime? toDate, string statuses = null)
        {
            string[] statuss = new string[]{};
            if(!string.IsNullOrEmpty(statuses))
            {
                statuss = splitter.Split(statuses);
            }

            using (var db = new GameCenterDBContext())
            {
                var payments = from p in db.Payments
                                   .Include(x => x.Member)
                                   .Include(x => x.PaymentStatus)
                                   .Include(x => x.PaymentType)
                                   .Include(x => x.Site)
                                   .Include(x => x.PaymentAccount)
                                   .Include(x => x.PaymentAccount.PaymentProvider)
                                   .Include(x => x.MemberBankAccount)
                                   .Include(x => x.Bank)
                                   .Include(x => x.Currency)
                               where p.MemberID == member.ID && p.SiteName == member.SiteName
                               && (fundIn == null || p.PaymentTypeCode == (fundIn.Value ? "FundIn" : "FundOut"))
                               && (fromDate == null || p.TransactionDate >= fromDate)
                               && (toDate == null || p.TransactionDate <= toDate)
                               && (statuss.Count() == 0 || statuss.Any(y => y == p.PaymentStatusCode))
                               select p;
                //foreach (var status in statuss) {
                //    payments = payments.Where(x => x.PaymentStatusCode == status);
                //}
                return payments.ToList();
            }            
        }


        public PaymentAccount GetMemberFunInPaymentAccount(int memberID)
        {
            using (var db = new GameCenterDBContext())
            {
                var a = from m in db.MemberPaymentAccountOptions
                        where m.MemberID == memberID
                        orderby m.IsDefault
                        select m;
                return null;
            }
        }



        public ICollection<PaymentProvider> GetAvailablePaymentProviders(int memberID, string siteName, string currency, bool forFundIn = true)
        {
            using (var db = new GameCenterDBContext())
            {
                var a = from m in db.MemberPaymentAccountOptions
                            .Include(x => x.PaymentAccount)
                            .Include(x => x.PaymentAccount.PaymentProvider)
                        where m.MemberID == memberID
                        && m.SiteName == siteName
                        && m.CurrencyCode == currency
                        && (forFundIn && m.PaymentTypeCode == "FundIn") || (!forFundIn && m.PaymentTypeCode == "FundOut")
                        orderby m.IsDefault
                        select m.PaymentAccount.PaymentProvider;
                return a.Distinct().ToList();
            }
        }


        public Result CreatePaymentCheckings(IEnumerable<PaymentFundOutCheckResult> checkings)
        {
            using (var db = new GameCenterDBContext())
            {
                var action = new Action(() =>
                {
                    db.PaymentFundOutCheckResults.AddRange(checkings);
                    db.SaveChanges();
                });
                var result = action.CallWithTryCatchEnvelope();
                if(!result.Success){
                    result.Exception.LogIt("Failed to add PaymentFundOutCheckResult");
                }

                return result.Success ? Result.ReturnSuccess() : new Result(result.Exception);
            }
        }

        public Result DeletePaymentCheckings(long paymentID, bool deleteAll = true)
        {
            using (var db = new GameCenterDBContext())
            {
                var action = new Action(() =>
                {
                    var oneTimeOnlys = db.PaymentFundOutCheckResults.Where(x => x.PaymentID == paymentID && (!deleteAll || x.CheckOneTimeOnly == false));
                    db.PaymentFundOutCheckResults.RemoveRange(oneTimeOnlys);
                    db.SaveChanges();
                });
                var result = action.CallWithTryCatchEnvelope();
                if (!result.Success)
                {
                    result.Exception.LogIt("Failed to delete PaymentFundOutCheckResult");
                }

                return result.Success ? Result.ReturnSuccess() : new Result(result.Exception);
            }
        }

        public ICollection<PaymentFundOutAmountChecking> GetSitePaymentFundOutAmountCheckings(string siteName)
        {
            using (var db = new GameCenterDBContext())
            {
                var checkings = db.PaymentFundOutAmountCheckings
                    .Include(x => x.Tags)
                    .Include(x => x.PaymentAccount)
                    .Where(x => x.SiteName == siteName && (x.PaymentAccount == null || x.PaymentAccount.Sites.Any(z => z.Name == siteName)))
                    .ToList();
                return checkings;
            }
            

        }


        public ICollection<Bank> GetBanks(string currency)
        {
            using(var c = new GameCenterDBContext())
            {
                var banks = from b in c.Banks
                                .Include(x=>x.Currencies)
                            where b.Currencies.Any(x => x.Code == currency)
                            select b;
                return banks.ToList();
            }
        }


        public bool PendingPaymentExist(Member member, bool isfundIn, int lessThanCount, DateTime? fromDate, DateTime? toDate)
        {
            using (var c = new GameCenterDBContext())
            {
                var counts = (from p in c.Payments
                              where (isfundIn && p.PaymentTypeCode == "FundIn") || (!isfundIn && p.PaymentTypeCode == "FundOut")
                              && (p.MemberID == member.ID)
                              && (p.PaymentStatusCode == "Pending")
                              && (fromDate == null || p.TransactionDate >= fromDate)
                              && (toDate == null || p.TransactionDate <= toDate)
                              select p).Count();
                return counts < lessThanCount;
            }
        }


        public Payment GetLatestPayment(Member member, bool? fundIn, params string[] statuses)
        {

            using (var db = new GameCenterDBContext())
            {
                var payment = from p in db.Payments
                                   .Include(x => x.Member)
                                   .Include(x => x.PaymentStatus)
                                   .Include(x => x.PaymentType)
                                   .Include(x => x.Site)
                                   .Include(x => x.PaymentAccount)
                                   .Include(x => x.PaymentAccount.PaymentProvider)
                                   .Include(x => x.MemberBankAccount)
                                   .Include(x => x.Bank)
                                   .Include(x => x.Currency)
                               where p.MemberID == member.ID && p.SiteName == member.SiteName
                               && (fundIn == null || p.PaymentTypeCode == (fundIn.Value ? "FundIn" : "FundOut"))
                               && (statuses.Count() == 0 || statuses.Any(y => y == p.PaymentStatusCode))
                               orderby p.ID descending
                               select p;
                return payment.FirstOrDefault();
            }
        }
    }
}
