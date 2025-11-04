namespace DataModels.PaymentPay365Model
{
    using DataModels.PaymentPay365Model.Metadata;
    using GameCenter;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;


    [MetadataType(typeof(MetaAccount))]
    public partial class Account : IEntityInsertable, IEntityUpdatable, IEntityDeletable, IAuditable
    {
        public override string ToString()
        {
            return this.Name;
        }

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
                    cbs = c.AccountBankCurrencies.Where(x => x.AccountName == this.Name).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
                }
                i.UpdatePaymentAccount("Pay365", this.Name, false, 480, true, false, cbs);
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
                    cbs = c.AccountBankCurrencies.Where(x => x.AccountName == this.Name).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
                }
                i.UpdatePaymentAccount("Pay365", this.Name, this.Active, 480, true, false, cbs);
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
            try
            {
                var i = new PaymentAccountIntegrator();
                if (i.PaymentAccountNameAppliedByOtherVendor("Pay365", this.Name))
                    throw new InvalidOperationException(Resources.PaymentAccountIntegratorResource.PaymentAccountNameApplied);
            }
            catch (Exception e)
            {
                args.ChangingEventArgs.Cancel = true;
                args.Page.MessageFail(e.Message);
            }
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var a = new Action(() =>
                {
                    var i = new PaymentAccountIntegrator();
                    CurrencyBank[] cbs;
                    using(var c = new PaymentPay365DataContext())
                    {
                        cbs = c.AccountBankCurrencies.Where(x => x.AccountName == this.Name).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).ToArray();
                    }
                    i.UpdatePaymentAccount("Pay365", this.Name, this.Active, 480, true, false, cbs);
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
        public abstract class MetaAccount
        {


            public string Name { get; set; }

            public string MerchantCode { get; set; }

            public string SecurityCode { get; set; }

            public string SubmitURL { get; set; }

            public string CreatedBy { get; set; }

            public Nullable<System.DateTime> CreatedDate { get; set; }

            public string UpdatedBy { get; set; }

            public Nullable<System.DateTime> UpdatedDate { get; set; }

            public bool Active { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<AccountBankCurrency> AccountBankCurrencies { get; set; }
            public virtual ICollection<Transfer> Transfers { get; set; }
        }
    }
}