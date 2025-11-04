namespace DataModels.OfflinePaymentGatewayModel
{
    using DataModels.OfflinePaymentGatewayModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.OPGBankAccountResource), Name = "BankAccount")]
    [MetadataType(typeof(MetaBankAccount))]
    [AllowDelete(false)]
    //[AllowDelete(false)]
    public partial class BankAccount
    {
        public override string ToString()
        {
            return string.Format("{0} - {2}", this.Bank, this.Currency, this.AccountNumber);
        }
    }

    namespace Metadata
    {

        public abstract class MetaBankAccount
        {


            public int ID { get; set; }




            [MyRequired]
            [Display(Order = 20000000, ResourceType = typeof(Resources.OPGBankAccountResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }
            public string BankCode { get; set; }



            [MyRequired]
            [Display(Order = 30000000, ResourceType = typeof(Resources.OPGBankAccountResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }




            [MyRequired]
            [Display(Order = 40000000, ResourceType = typeof(Resources.OPGBankAccountResource), Name = "AccountName")]
            public string AccountName { get; set; }




            [MyRequired]
            [Display(Order = 50000000, ResourceType = typeof(Resources.OPGBankAccountResource), Name = "AccountNumber")]
            public string AccountNumber { get; set; }



            [ScaffoldColumn(false)]
            [Display(Order = 60000000, ResourceType = typeof(Resources.OPGBankAccountResource), Name = "Merchants")]
            public virtual ICollection<Merchant> Merchants { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 70000000, ResourceType = typeof(Resources.OPGBankAccountResource), Name = "Description")]
            public string Description { get; set; }




            [Display(Order = 80000000, ResourceType = typeof(Resources.OPGBankAccountResource), Name = "Active")]
            public Nullable<int> Active { get; set; }






            [ScaffoldColumn(false)]
            public virtual ICollection<Transfer> Transfers { get; set; }




            




        }
    }
}