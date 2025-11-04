namespace DataModels.PaymentVisionModel
{
    using DataModels.PaymentVisionModel.Metadata;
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

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            try
            {
                var i = new PaymentAccountIntegrator();
                if (i.PaymentAccountNameAppliedByOtherVendor("Vision", this.Name))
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
                    CurrencyBank[] bcs;
                    using (var c = new PaymentVisionDataContext())
                    {
                        bcs = c.AccountBankCurrencies.Where(x => x.AccountName == this.Name).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.Bank.Code, CurrencyCode = x.CurrencyCode.ToUpper() }).ToArray();
                    }
                    i.UpdatePaymentAccount("Vision", this.Name, this.Active ?? true, 480, false, true, bcs);
                });
            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Vision Account Inserted.");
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
                    bcs = c.AccountBankCurrencies.Where(x => x.AccountName == this.Name).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.Bank.Code, CurrencyCode = x.CurrencyCode.ToUpper() }).ToArray();
                }
                i.UpdatePaymentAccount("Vision", this.Name, this.Active ?? true, 480, false, true, bcs);
            });
            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Vision Account Updated.");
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
                    bcs = c.AccountBankCurrencies.Where(x => x.AccountName == this.Name).ToList().ConvertAll(x => new CurrencyBank() { BankCode = x.Bank.Code, CurrencyCode = x.CurrencyCode.ToUpper() }).ToArray();
                }

                i.UpdatePaymentAccount("Vision", this.Name, false, 480, false, true, bcs);
            });
            var result = a.CallWithTryCatchEnvelope();
            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("Exception occur during Vision Account Deleted.");
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.FailedToDeActivePaymentAccount);
            }
        }

    }

    namespace Metadata
    {
        public abstract class MetaAccount
        {
            public string Name { get; set; }
            public int MerchantID { get; set; }
            public string SecurityCode { get; set; }
            public string PayOutBankAccountCode { get; set; }
            public Nullable<bool> Active { get; set; }
            public Nullable<int> Balance { get; set; }
            public string CreatedBy { get; set; }
            public Nullable<System.DateTime> CreatedDate { get; set; }
            public string UpdatedBy { get; set; }
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            public virtual ICollection<FundOut> FundOuts { get; set; }
            //public virtual ICollection<Bank> Banks { get; set; }
        }
    }
}