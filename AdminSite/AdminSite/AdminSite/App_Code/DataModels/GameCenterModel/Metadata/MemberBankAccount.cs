namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberBankAccountResource), Name = "MemberBankAccount")]
    [MetadataType(typeof(Metadata.MetaMemberBankAccount))]
    [AllowInsert(false)]
    [AllowDelete(false)]
    public partial class MemberBankAccount
    {
        public override string ToString()
        {
            return string.Format("{0} - {1}", this.Bank, this.AccountNumber);
        }
    }

    namespace Metadata
    {


        [EntityUIHint("Tabs")]
        public abstract class MetaMemberBankAccount
        {
            [ScaffoldColumn(false)]
            public int ID { get; set; }


            [AllowUpdateColumn(false)]
            [UIHint("ForeignKeyText", null
                , UIHintParams.ForeignKeyTextPropertyName, "Code")]
            [Display(Order = 1000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "Member")]
            public virtual Member Member { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<int> MemberID { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 2000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }
            [ScaffoldColumn(false)]
            public string BankCode { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 3000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            [ScaffoldColumn(false)]
            public string CurrencyCode { get; set; }




            [AllowUpdateColumn(false)]
            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "AccountName")]
            public string AccountName { get; set; }


            [AllowUpdateColumn(false)]
            [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "AccountNumber")]
            public string AccountNumber { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 6000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "Branch")]
            public string Branch { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 7000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "Address")]
            public string Address { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 8000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "State")]
            public string State { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 9000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "City")]
            public string City { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 10000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "PostCode")]
            public string PostCode { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 11000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "Nation")]
            public virtual Nation Nation { get; set; }
            public string NationCode { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 11500, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "Disabled")]
            public Nullable<bool> Disabled { get; set; }


            
            [Display(Order = 12000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "VerifiedPassed")]
            public Nullable<bool> VerifiedPassed { get; set; }


            [Display(Order = 13000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "VerifiedPassedRemark")]
            public string VerifiedPassedRemark { get; set; }




            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.List | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, Member, PaymentStatus, MemberBankAccount, PaymentAccount, Currency, Amount, Fee"
                , UIHintParams.GridViewShowActionColumns, true)]
            [Display(Order = 6000, ResourceType = typeof(Resources.MemberBankAccountResource), Name = "FundOutPayments")]
            public virtual ICollection<FundOutPayment> FundOutPayments { get; set; }
        }
    }
}