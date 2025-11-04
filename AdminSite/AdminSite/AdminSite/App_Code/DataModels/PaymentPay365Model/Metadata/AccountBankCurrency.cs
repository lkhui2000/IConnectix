namespace DataModels.PaymentPay365Model
{
    using DataModels.PaymentPay365Model.Metadata;
    using GameCenter;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;
    
    [MetadataType(typeof(MetaAccountBankCurrency))]
    public partial class AccountBankCurrency : IEntityInsertable, IEntityUpdatable, IEntityDeletable
    {
        public void Deleting(object sender, EntityChangingEventArg args)
        {

        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var a = new Action(() =>
            {
                var i = new PaymentAccountIntegrator();
                CurrencyBank[] cbs;
                using (var c = new PaymentPay365DataContext())
                {
                    cbs = c.AccountBankCurrencies.Where(x => x.AccountName == this.AccountName).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
                }
                i.UpdatePaymentAccount("Pay365", this.AccountName, true, 480, true, false, cbs);
            });

            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Pay365 Account Deleted.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToDeActivePaymentAccount);
            }
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {

        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var a = new Action(() =>
            {
                var i = new PaymentAccountIntegrator();
                CurrencyBank[] cbs;
                using (var c = new PaymentPay365DataContext())
                {
                    cbs = c.AccountBankCurrencies.Where(x => x.AccountName == this.AccountName).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
                }
                i.UpdatePaymentAccount("Pay365", this.AccountName, true, 480, true, false, cbs);
            });

            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Pay365 Account Updated.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToUpdatePaymentAccount);
            }
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {

        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
           var a = new Action(() =>
                {
                    var i = new PaymentAccountIntegrator();
                    CurrencyBank[] cbs;
                    using(var c = new PaymentPay365DataContext())
                    {
                        cbs = c.AccountBankCurrencies.Where(x => x.AccountName == this.AccountName).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
                    }
                    i.UpdatePaymentAccount("Pay365", this.AccountName, true, 480, true, false, cbs);
                });

            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Pay365 Account Inserted.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToInsertPaymentAccount);
            }
        }
    }

    namespace Metadata
    {
        public abstract class MetaAccountBankCurrency
        {
            public string AccountName { get; set; }

            public string BankCode { get; set; }

            public string CurrencyCode { get; set; }

            public virtual Account Account { get; set; }
            public virtual Bank Bank { get; set; }
            public virtual Currency Currency { get; set; }
        }
    }
}