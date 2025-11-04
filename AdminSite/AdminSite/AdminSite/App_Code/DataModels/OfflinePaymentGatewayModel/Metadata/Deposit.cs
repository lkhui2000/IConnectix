namespace DataModels.OfflinePaymentGatewayModel
{
    using DataModels.GameCenterModel;
    using DataModels.OfflinePaymentGatewayModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;


    [LocalizeDisplayName(ResourceType = typeof(Resources.OPGDepositResource), Name = "Deposit")]
    [AllowDelete(false)]
    [MetadataType(typeof(MetaDeposit))]
    public partial class Deposit : IAuditable, IEntityInsertable
    {
        public override string ToString()
        {
            return this.ID.ToString("{0:000000}");
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            // Create a Payment Instance   
            using (var c = new BackOfficeGameCenterDataContext())
            {
                //var siteName = c.Sites.Where(x=>x.PaymentAccounts.Any(x=>x.))
                //var memberID = c.Members.Where(x=>x.Code == this.CustomerID).FirstOrDefault().ID;
                

                //var fundIn = new FundInPayment()
                //{
                //    Amount = this.Amount,
                //    BankCode = this.BankCode,
                //    ClientIP = null,
                //    CurrencyCode = this.CurrencyCode,
                //    Fee = 0,
                //    MemberID = memberID, 
                //};
            }
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            throw new NotImplementedException();
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaDeposit
        {
            #region Properties

            [ScaffoldColumn(true)]
            [HideColumnIn(PageTemplate.Insert)]
            [DisplayFormat(DataFormatString="{0:000000}")]
            [Display(Order = 10000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "ID")]
            public long ID { get; set; }


            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 20000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "Merchant")]
            public virtual Merchant Merchant { get; set; }
            public Nullable<int> MerchantID { get; set; }



            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 25000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "SiteName")]
            public string SiteName { get; set; }



            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 35000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "CustomerID")]
            public string CustomerID { get; set; }




            [Display(Order = 30000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "BankAccount")]
            public virtual BankAccount BankAccount { get; set; }
            public Nullable<int> BankAccountID { get; set; }




            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 40000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "TransferMethod")]
            public virtual TransferMethod TransferMethod { get; set; }
            public string TransferMethodCode { get; set; }




            [MyRequired]
            [AllowUpdateColumn(false)]
            [Display(Order = 50000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }



            [CurrencyFormat]
            [AllowUpdateColumn(false)]
            [FilterUIHint("NumberRange")]
            [MyRequired]
            [Display(Order = 55000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [Display(Order = 60000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }
            public string BankCode { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [FilterUIHint("Contains")]
            [MyRequired]
            [Display(Order = 70000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "BankAccountName")]
            public string BankAccountName { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [FilterUIHint("Contains")]
            [MyRequired]
            [Display(Order = 80000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "BankAccountNumber")]
            public string BankAccountNumber { get; set; }



            

            [FilterUIHint("Contains")]
            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [MyRequired]
            [Display(Order = 90000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "BankRefID")]
            public string BankRefID { get; set; }



            [ScaffoldColumn(false)]
            [Display(Order = 91000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "RefID")]
            public string RefID { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [UIHint("Date")]
            [Display(Order = 100000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }





            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 117000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "CustomerRemarks")]
            public string CustomerRemarks { get; set; }






            [Display(Order = 120000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "TransferStatus")]
            public virtual TransferStatus TransferStatus { get; set; }
            public string TransferStatusCode { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 1300000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "UpdateRemarks")]
            public string UpdateRemarks { get; set; }


            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 130000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 140000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 150000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }



            
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 160000000, ResourceType = typeof(Resources.OPGDepositResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            #endregion 



        }
    }
}