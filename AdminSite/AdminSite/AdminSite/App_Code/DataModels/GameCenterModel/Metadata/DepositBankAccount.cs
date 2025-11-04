namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.DepositBankAccountResource), Name = "DepositBankAccount")]
    [MetadataType(typeof(MetaDepositBankAccount))]
    [AllowDelete(false)]
    //[AllowDelete(false)]
    public partial class DepositBankAccount
    {
        public override string ToString()
        {
            return string.Format("{0} - {2}", this.Bank, this.Currency, this.AccountNumber);
        }
    }

    namespace Metadata
    {

        public abstract class MetaDepositBankAccount
        {

            public int ID { get; set; }

            [MyRequired]
            [Display(Order = 100000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [MyRequired]
            [Display(Order = 120000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "AccountName")]
            public string AccountName { get; set; }

            [MyRequired]
            [Display(Order = 130000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "AccountNumber")]
            public string AccountNumber { get; set; }


            [MyRequired]
            [Display(Order = 140000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }
            public string BankCode { get; set; }

            [MyRequired]
            [Display(Order = 150000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "Branch")]
            public string Branch { get; set; }

            [MyRequired]
            [Display(Order = 160000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "Province")]
            public string Province { get; set; }

            //[ScaffoldColumn(false)]
            //[Display(Order = 60000000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "Merchants")]
            //public virtual ICollection<Merchant> Merchants { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 170000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 180000, ResourceType = typeof(Resources.DepositBankAccountResource), Name = "Active")]
            public Nullable<int> Active { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Deposit> Deposits { get; set; }

        }
    }
}
