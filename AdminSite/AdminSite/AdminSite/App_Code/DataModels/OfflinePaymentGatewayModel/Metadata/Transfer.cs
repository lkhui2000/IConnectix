namespace DataModels.OfflinePaymentGatewayModel
{
    using DataModels.GameCenterModel;
    using DataModels.OfflinePaymentGatewayModel.Helper;
    using DataModels.OfflinePaymentGatewayModel.Metadata;
    using DynamicData;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.DynamicData;


    [LocalizeDisplayName(ResourceType = typeof(Resources.OPGTransferResource), Name = "Transfer")]
    [MetadataType(typeof(MetaTransfer))]
    [AllowInsert(false)]
    [AllowDelete(false)]
    [ScaffoldTable(false)]
    public partial class Transfer : IAuditable, IEntityUpdatable
    {
        public override string ToString()
        {
            return string.Format("{0:0000000}", this.ID);
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var merchant = this.Merchant;
            var transferID =this.ID;
            var success = APITransferCallBackCaller.Call(merchant.ResponseURL, this.ID, 1);
            if (!success)
            {
                args.Page.MessageFail(Resources.PaymentAccountIntegratorResource.FailedToDoTransfeerCallBack);
            }
        }
    }

    namespace Metadata
    {



        [EntityUIHint("DetailAndList")]
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaTransfer
        {


            #region Properties
            

            [FilterUIHint("MultipleWhere")]
            [Editable(false)]
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString="{0:0000000}")]
            [Display(Order = 10000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "ID")]
            public long ID { get; set; }








            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaTransfer)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_TransferStatus")]            
            [Display(Order = 20000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "TransferStatus")]
            public virtual TransferStatus TransferStatus { get; set; }
            public string TransferStatusCode { get; set; }



            [Editable(false)]
            [Display(Order = 30000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "Merchant")]
            public virtual Merchant Merchant { get; set; }
            public Nullable<int> MerchantID { get; set; }





            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From1MonthAgo
                , FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 3
                )]
            [Editable(false)]
            [UIHint("Datetime", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 40000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "TransferDate")]
            public Nullable<System.DateTime> TransferDate { get; set; }




            [Editable(false)]
            [ScaffoldColumn(false)]
            [Display(Order = 50000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "BankAccount")]
            public virtual BankAccount BankAccount { get; set; }
            public Nullable<int> BankAccountID { get; set; }




            [Editable(false)]
            [Display(Order = 54000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "BankAccountName")]
            public string BankAccountName { get; set; }




            [Editable(false)]
            [Display(Order = 58000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "BankAccountNumber")]
            public string BankAccountNumber { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [Editable(false)]
            [Display(Order = 60000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }
            public string BankCode { get; set; }




            [Editable(false)]
            [Display(Order = 70000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }




            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Editable(false)]
            [Display(Order = 80000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }



            [Editable(false)]
            [FilterUIHint("Contains")]
            [UIHint("ReferRecord", null
                , UIHintParams.ReferRecordModelName, "GameCenter"
                , UIHintParams.ReferRecordTableName, "FundInPayment"
                , UIHintParams.ReferRecordColumnName, "ID"
                , UIHintParams.ReferRecordPageAction, "Details"
                )]
            //[HideColumnIn(PageTemplate.List)]
            [Display(Order = 90000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "RefID")]
            public string RefID { get; set; }



            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 100000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "CustomerID")]
            public string CustomerID { get; set; }



            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 110000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "Remark")]
            public string Remark { get; set; }














            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 120000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "ClientIP")]
            public string ClientIP { get; set; }



            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 130000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "UserRemark")]
            public string UserRemark { get; set; }



            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 140000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "UserBankTransferRefID")]
            public string UserBankTransferRefID { get; set; }



            
            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "TransferImage1"
                , UIHintParams.GridViewShowActionColumns, false
                , UIHintParams.GridViewShowGridHeader, false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 150000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "TransferImages")]
            public virtual ICollection<TransferImage> TransferImages { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            //[ScaffoldColumn(false)]
            //[AllowNavigation(Authorizations.Admin_Support_OfflinePaymentGateway)]
            [Display(Order = 160000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "SubmittedIP")]
            public string SubmittedIP { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            //[ScaffoldColumn(false)]
            //[AllowNavigation(Authorizations.Admin_Support_OfflinePaymentGateway)]
            [Display(Order = 170000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "UID")]
            public Nullable<System.Guid> UID { get; set; }



            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            //[ScaffoldColumn(false)]
            //[AllowNavigation(Authorizations.Admin_Support_OfflinePaymentGateway)]
            [Display(Order = 180000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "ReturnFrontURL")]
            public string ReturnFrontURL { get; set; }



            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            //[ScaffoldColumn(false)]
            //[AllowNavigation(Authorizations.Admin_Support_OfflinePaymentGateway)]
            [Display(Order = 190000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "ReturnBackURL")]
            public string ReturnBackURL { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            //[ScaffoldColumn(false)]
            //[AllowNavigation(Authorizations.Admin_Support_OfflinePaymentGateway)]
            [Display(Order = 200000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "EncryptionSign")]
            public string EncryptionSign { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List )]
            [ScaffoldColumn(false)]
            //[AllowNavigation(Authorizations.Admin_Support_OfflinePaymentGateway)]
            [Display(Order = 210000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "Language1")]
            public virtual Language Language1 { get; set; }
            public string Language { get; set; }





            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 220000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 230000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 240000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }



            [FilterUIHint("Where")]
            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 250000000, ResourceType = typeof(Resources.OPGTransferResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }






            [ScaffoldColumn(false)]
            public string RecipientEmail { get; set; }


            #endregion


            #region ForeignKeyPopulation

            public static IQueryable<TransferStatus> ForeignKeyPopulation_TransferStatus(IQueryable<TransferStatus> query, TransferStatus original, List<IObservable> observingSubjects)
            {
                if (original == null) 
                    return query.Where(x => x.Code != "Pending" && x.Code != "Saved");

                if (original.Code.In("Approved", "Rejected"))
                    return query.Where(x => x.Code == original.Code);

                if (original.Code.In("Saved", "Pending"))
                    return query.Where(x => x.Code == "Approved" || x.Code == "Rejected" || x.Code == original.Code);

                return query;
            }


            #endregion

        }
    }
}