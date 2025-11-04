using NotAClue.ComponentModel.DataAnnotations;

namespace DataModels.GameCenterModel
{
    using Metadata;
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Data.Entity;
    using System.Linq;

    [AllowDelete(false)]
    [LocalizeDisplayName(ResourceType = typeof(Resources.DepositAccountResource), Name = "DepositAccount")]
    [MetadataType(typeof(MetaDepositAccount))]
    public partial class DepositAccount : IEntityInsertable, IEntityUpdatable//, IEntityDeletable
    {
        public override string ToString()
        {
            return this.Name + (string.IsNullOrEmpty(this.Remarks) ? "" : string.Format("({0})", this.Remarks));
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            var i = new PaymentAccountIntegrator();
            if (i.PaymentAccountNameAppliedByOtherVendor("Offline", this.Name))
            {
                args.Page.MessageError(Resources.PaymentAccountIntegratorResource.PaymentAccountNameApplied);
            }
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var currencyBanks = this.DepositBankAccounts.Select(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).Distinct().ToArray();
            var i = new PaymentAccountIntegrator();
            i.UpdatePaymentAccount("Offline", this.Name, this.Active, 480, true, false, currencyBanks);
            //i.UpdatePaymentAccount("Offline", this.Name, true, 480, true, false, new CurrencyBank[] { });

        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
            //throw new NotImplementedException();
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var currencyBanks = this.DepositBankAccounts.Select(x => new CurrencyBank() { BankCode = x.BankCode, CurrencyCode = x.CurrencyCode }).Distinct().ToArray();
            var i = new PaymentAccountIntegrator();
            i.UpdatePaymentAccount("Offline", this.Name, this.Active, 480, true, false, currencyBanks);
        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new PaymentAccountIntegrator();
            i.UpdatePaymentAccount("Offline", this.Name, false, 480, true, false, new CurrencyBank[] { });
        }
    }

    namespace Metadata
    {

        //[DisplayColumn("Name", "Name", false)]
        public abstract class MetaDepositAccount
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.DepositAccountResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 1100, ResourceType = typeof(Resources.DepositAccountResource), Name = "Remarks")]
            public string Remarks { get; set; }

            ////[HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            //[UIHint("Text")]
            //[Display(Order = 1200, ResourceType = typeof(Resources.DepositAccountResource), Name = "Setting")]
            //public string Settings { get; set; }

            [Display(Order = 1300, ResourceType = typeof(Resources.DepositAccountResource), Name = "Active")]
            public bool Active { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Deposit> Deposits { get; set; }

            //[ScaffoldColumn(false)]
            [Display(Order = 10000000, ResourceType = typeof(Resources.DepositAccountResource), Name = "DepositBankAccounts")]
            public virtual ICollection<DepositBankAccount> DepositBankAccounts { get; set; }


            
        }
    }
}