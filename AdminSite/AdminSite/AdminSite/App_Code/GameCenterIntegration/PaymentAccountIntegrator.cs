using DataModels.GameCenterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace GameCenter
{

    public interface IPaymentIntegratorRepository
    {
        bool PaymentAccountExist(string paymentProviderCode, string accountName);

        bool PaymentAccountNameApplied(string paymentProviderCode, string accountName);

        void UpdatePaymentAccount(string paymentProviderCode, string accountName, bool active, int timezoneOffset, bool supportFundIn, bool supporFundOut, CurrencyBank[] currencyBanks);

        void InsertNewPaymentAccount(string paymentProviderCode, string accountName, bool active, int timezoneOffset, bool supportFundIn, bool supporFundOut, CurrencyBank[] currencyBanks);

    }

    public class CurrencyBank
    {
        public string BankCode {get; set;}
        public string CurrencyCode {get; set;}
    }


    public class DefaultPaymentIntegratorRepository : IPaymentIntegratorRepository
    {
        public bool PaymentAccountExist(string paymentProviderCode, string accountName)
        {
            using (var c = new BackOfficeGameCenterDataContext())
            {
                return c.PaymentAccounts.Where(x => x.PaymentProviderCode == paymentProviderCode && x.Name == accountName).Count() > 0;
            }
        }

        public bool PaymentAccountNameApplied(string paymentProviderCode, string accountName)
        {
            using (var c = new BackOfficeGameCenterDataContext())
            {
                return c.PaymentAccounts.Where(x => x.PaymentProviderCode != paymentProviderCode && x.Name == accountName).Count() > 0;
            }
        }

        public void UpdatePaymentAccount(string paymentProviderCode, string accountName, bool active, int timezoneOffset, bool supportFundIn, bool supporFundOut, CurrencyBank[] currencyBanks)
        {
            using (var c = new BackOfficeGameCenterDataContext())
            {
                var a = c.PaymentAccounts
                    .Include(z=>z.Currencies)
                    .Where(x => x.PaymentProviderCode == paymentProviderCode && x.Name == accountName).FirstOrDefault();
                a.Active = active;
                a.TimezoneOffset = timezoneOffset;
                a.SupportFundIn = supportFundIn;
                a.SupportFundOut = supporFundOut;

                var latestCurrencies = currencyBanks.ToList().ConvertAll(x => x.CurrencyCode).Distinct().ToList().ConvertAll(x =>
                {
                    return c.Currencies.Find(x);
                });
                var existingsCurrencies = a.Currencies.ToList();

                var exceptCurrencies = existingsCurrencies.Except(latestCurrencies).ToList();
                var newCurrencies = latestCurrencies.Except(existingsCurrencies).ToList();

                exceptCurrencies.ForEach(x => { 
                    c.Currencies.Attach(x);
                    a.Currencies.Remove(x);
                });
                newCurrencies.ForEach(x => {
                    c.Currencies.Attach(x);
                    a.Currencies.Add(x);
                });

                c.SaveChanges();


                
                var latests = currencyBanks.ToList().ConvertAll(z => new PaymentAccountBankCurrency() { BankCode = z.BankCode, CurrencyCode = z.CurrencyCode, PaymentAccountID = a.ID });
                var existings = c.PaymentAccountBankCurrencies.Where(x => x.PaymentAccountID == a.ID).ToList();

                var excepts = existings.Except(latests);
                var news = latests.Except(existings);

                c.PaymentAccountBankCurrencies.RemoveRange(excepts);
                c.PaymentAccountBankCurrencies.AddRange(news);
                c.SaveChanges();


                
            }
        }

        public void InsertNewPaymentAccount(string paymentProviderCode, string accountName, bool active, int timezoneOffset, bool supportFundIn, bool supporFundOut, CurrencyBank[] currencyBanks)
        {
            using (var c = new BackOfficeGameCenterDataContext())
            {
                var account = new PaymentAccount()
                {
                    Name = accountName,
                    PaymentProviderCode = paymentProviderCode,
                    Active = active,
                    TimezoneOffset = timezoneOffset,
                    SupportFundIn = supportFundIn,
                    SupportFundOut = supporFundOut
                };
                c.PaymentAccounts.Add(account);
                c.SaveChanges();

                var pcbs  = currencyBanks.ToList().ConvertAll(x=>new PaymentAccountBankCurrency(){ PaymentAccountID = account.ID, BankCode=x.BankCode, CurrencyCode=x.CurrencyCode});
                c.PaymentAccountBankCurrencies.AddRange(pcbs);
                c.SaveChanges();

                var currencies = currencyBanks.ToList().ConvertAll(x => x.CurrencyCode).Distinct().ToList().ConvertAll(x =>
                {
                    return c.Currencies.Find(x);
                });
                currencies.ForEach(x =>
                {
                    c.Currencies.Attach(x);
                    account.Currencies.Add(x);
                });

                c.SaveChanges();
            }
        }
    }

    public class PaymentAccountIntegrator
    {

        public IPaymentIntegratorRepository Repository { get; set; }


        public PaymentAccountIntegrator():this(new DefaultPaymentIntegratorRepository())
        { 
        }
        public PaymentAccountIntegrator(IPaymentIntegratorRepository repository) 
        {
            this.Repository = repository;
        }


        public bool PaymentAccountNameAppliedByOtherVendor(string paymentProviderCode, string accountName)
        {
            return this.Repository.PaymentAccountNameApplied(paymentProviderCode, accountName);
        }

        public void UpdatePaymentAccount(string paymentProviderCode, string accountName, bool active, int timezoneOffset, bool supportFundIn, bool supportFundOut, CurrencyBank[] currencyBanks)
        {
            if (this.PaymentAccountNameAppliedByOtherVendor(paymentProviderCode, accountName))
                throw new InvalidOperationException(Resources.PaymentAccountIntegratorResource.PaymentAccountNameApplied);

            var exist = this.Repository.PaymentAccountExist(paymentProviderCode, accountName);
            if (exist)
            {
                this.Repository.UpdatePaymentAccount(paymentProviderCode, accountName, active, timezoneOffset, supportFundIn, supportFundOut, currencyBanks);
            }
            else {
                this.Repository.InsertNewPaymentAccount(paymentProviderCode, accountName, active, timezoneOffset, supportFundIn, supportFundOut, currencyBanks);
            }
        }

        //public bool PaymentAccountExist(string paymentProviderCode, string accountName)
        //{
        //    using (var c = new GameCenterDataContext())
        //    {
        //        return c.PaymentAccounts.Where(x => x.PaymentProviderCode == paymentProviderCode && x.Name == accountName).Count() > 0;
        //    }
        //}

        //public bool PaymentAccountNameApplied(string paymentProviderCode, string accountName)
        //{
        //    using (var c = new GameCenterDataContext())
        //    {
        //        return c.VendorAccounts.Where(x => x.Name == accountName && x.VendorCode != vendorCode).Count() > 0;
        //    }
        //}

        //public void UpdateVendorAccount(string vendorCode, string accountName, bool active, int timezoneOffset, int fiscalTimeOffset, bool supportWebSite, bool supportMobile, string remarks)
        //{ 

        //}
    }

}