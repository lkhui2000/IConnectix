namespace DataModels.PaymentVisionModel
{
    using DataModels.PaymentVisionModel.Metadata;
    using GameCenter;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;

    [MetadataType(typeof(MetaAccountBankCurrency))]
    public partial class AccountBankCurrency : IEntityInsertable, IEntityUpdatable, IEntityDeletable
    {
        public void Inserting(object sender, EntityChangingEventArg args)
        {
         
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var a = new Action(() =>
            {
                var i = new PaymentAccountIntegrator();
                CurrencyBank[] bcs;
                using (var c = new PaymentVisionDataContext())
                {
                    bcs = c.AccountBankCurrencies.Where(x => x.AccountName == this.AccountName).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.Bank.Code, CurrencyCode = x.CurrencyCode.ToUpper() }).ToArray();
                }
                i.UpdatePaymentAccount("Vision", this.AccountName, true, 480, false, true, bcs);
            });
            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Vision Account Bank Currency Inserted.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToInsertPaymentAccount);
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
                CurrencyBank[] bcs;
                using (var c = new PaymentVisionDataContext())
                {
                    bcs = c.AccountBankCurrencies.Where(x => x.AccountName == this.AccountName).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.Bank.Code, CurrencyCode = x.CurrencyCode.ToUpper() }).ToArray();
                }
                i.UpdatePaymentAccount("Vision", this.AccountName, true, 480, false, true, bcs);
            });
            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Vision Account Bank Currency Updated.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToUpdatePaymentAccount);
            }
        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {

        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var a = new Action(() =>
            {
                var i = new PaymentAccountIntegrator();
                CurrencyBank[] bcs;
                using (var c = new PaymentVisionDataContext())
                {
                    bcs = c.AccountBankCurrencies.Where(x => x.AccountName == this.AccountName).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.Bank.Code, CurrencyCode = x.CurrencyCode.ToUpper() }).ToArray();
                }
                i.UpdatePaymentAccount("Vision", this.AccountName, true, 480, false, true, bcs);
            });
            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Vision Account Bank Currency Deleted.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToDeActivePaymentAccount);
            }
         
        }

    }

    namespace Metadata
    {
        public abstract class MetaAccountBankCurrency
        {
            public string AccountName { get; set; }

            public int BankID { get; set; }

            public string CurrencyCode { get; set; }

            public virtual Account Account { get; set; }
            public virtual Bank Bank { get; set; }
            public virtual Currency Currency { get; set; }
        }
    }
}