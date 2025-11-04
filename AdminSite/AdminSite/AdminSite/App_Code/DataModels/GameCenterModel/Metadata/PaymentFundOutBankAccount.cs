namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;



    [LocalizeDisplayName(ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "PaymentFundOutBankAccount")]
    [MetadataType(typeof(MetaPaymentFundOutBankAccount))]
    [AllowDelete(false)]
    [AllowInsert(Authorizations.Admin_Site_FundOutPayment_FundOutBankAccount_ViewCreateEditFundOutBankAccounts)]
    [AllowUpdate(Authorizations.Admin_Site_FundOutPayment_FundOutBankAccount_ViewCreateEditFundOutBankAccounts)]
    [AllowNavigation(
        Authorizations.Admin_Site_FundOutPayment_FundOutBankAccount_ViewCreateEditFundOutBankAccounts, 
        Authorizations.Admin_Site_FundOutPayment_FundOutBankAccount_ViewFundOutBankAccounts)]

    public partial class PaymentFundOutBankAccount : IAuditable
    {
        public override string ToString()
        {
            return string.Format("{0} - {1}", this.Bank, this.AccountNumber);
        }
    }



    namespace Metadata
    {

        public abstract class MetaPaymentFundOutBankAccount
        {


            [Display(Order = 100000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "ID")]
            public int ID { get; set; }


            
            [AllowUpdateColumn(false)]
            [Display(Order = 200000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }



            [Display(Order = 300000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }
            public string BankCode { get; set; }



            [FilterUIHint("Contains")]
            [Display(Order = 400000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "AccountName")]
            public string AccountName { get; set; }



            [FilterUIHint("Contains")]
            [Display(Order = 500000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "AccountNumber")]
            public string AccountNumber { get; set; }





            [HideColumnIn(PageTemplate.List)]
            [FilterUIHint("Contains")]
            [Display(Order = 600000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "Description")]
            public string Description { get; set; }





            [Display(Order = 700000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }


            
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 800000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 900000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1100000, ResourceType = typeof(Resources.PaymentFundOutBankAccountResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }





            [ScaffoldColumn(false)]
            public virtual ICollection<FundOutPayment> FundOutPayments { get; set; }
        }
    }
}