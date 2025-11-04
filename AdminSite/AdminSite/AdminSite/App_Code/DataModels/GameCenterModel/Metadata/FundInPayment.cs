namespace DataModels.GameCenterModel
{

    using DynamicData;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web;


    [LocalizeDisplayName(ResourceType = typeof(Resources.FundInPaymentResource), Name = "FundInPayment")]
    [MetadataType(typeof(Metadata.MetaFundInPayment))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowNavigation(Authorizations.Admin_Site_FundInPayment_ViewFundInPayment, Authorizations.Admin_Site_FundInPayment_ApproveRejectFundInPayment, Authorizations.Admin_Site_FundInPayment_AfterApproveRejectFundInPayment)]
    [AllowUpdate(Authorizations.Admin_Site_FundInPayment_ApproveRejectFundInPayment, Authorizations.Admin_Site_FundInPayment_AfterApproveRejectFundInPayment)]
    public partial class FundInPayment : IAuditable
    {
        public override string ToString()
        {
            return String.Format("{0:000000}", this.ID);
        }
    }

    namespace Metadata
    {
        [Highligh(typeof(MetaFundInPayment), "GetFundInPaymentHighligh")]
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaFundInPayment
        {


            [FilterUIHint("Where")]
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString = "{0:000000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "ID")]
            public long ID { get; set; }


            [MyRequired]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaFundInPayment)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_PaymentStatus")]
            [Display(Order = 2000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "PaymentStatus")]
            public virtual PaymentStatus PaymentStatus { get; set; }

            [ScaffoldColumn(false)]
            public string PaymentStatusCode { get; set; }



            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Editable(false, AllowInitialValue = true)]
            [Display(Order = 3000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Member"
                , AutoGenerateFilter = true)]
            public virtual Member Member { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<int> MemberID { get; set; }




            [Editable(false)]
            [Display(Order = 4000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }

            [ScaffoldColumn(false)]
            public string BankCode { get; set; }




            [Editable(false)]
            [Display(Order = 5000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }

            [ScaffoldColumn(false)]
            public string CurrencyCode { get; set; }




            [Editable(false)]
            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 6000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }




            [Editable(false)]
            [CurrencyFormat]
            [Display(Order = 7000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Fee")]
            public Nullable<decimal> Fee { get; set; }



            [Editable(false)]
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From6MonthAgo
                , FilterHintParams.DateRangeIncludeTime, true
                //, FilterHintParams.DateRangeRequired, true
                //, FilterHintParams.DateRangeMonthRange, 6
                )]
            [UIHint("Datetime", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false
                )]
            [Display(Order = 8000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }



            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 9000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "ClientIP", AutoGenerateFilter=false)]
            public virtual IP IP { get; set; }
            public string ClientIP { get; set; }




            [Editable(false)]
            [Display(Order = 10000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "Site")]
            public virtual Site Site { get; set; }

            [ScaffoldColumn(false)]
            public string SiteName { get; set; }




            [Editable(false)]
            [Display(Order = 11000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "PaymentAccount")]
            public virtual PaymentAccount PaymentAccount { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<int> PaymentAccountID { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "UID")]
            public Nullable<System.Guid> UID { get; set; }




            [Editable(false)]
            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "ReturnURLFront")]
            public string ReturnURLFront { get; set; }



            [Editable(false)]
            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "ReturnURLBack")]
            public string ReturnURLBack { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14500, ResourceType = typeof(Resources.FundInPaymentResource), Name = "UpdateRemarks")]
            public string UpdateRemarks { get; set; }



            [Editable(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 15000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 17000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            [Editable(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 18000, ResourceType = typeof(Resources.FundInPaymentResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Deposit> Deposits { get; set; }






            #region ForeignKeyPopulation_PaymentStatus functions

            public static IQueryable<PaymentStatus> ForeignKeyPopulation_PaymentStatus(IQueryable<PaymentStatus> query, PaymentStatus paymentStatus, List<IObservable> subjects)
            {
                var context = HttpContext.Current;
                var approveRejectAfterApproveReject = context.IsCurrentUserInRoles(Authorizations.Admin_Site_FundInPayment_AfterApproveRejectFundInPayment);

                
                var filtered = query;

                var existingCode = (paymentStatus == null ? "" : paymentStatus.Code);
                if (existingCode.In("Rejected", "Approved", "Done", "Failed") && !approveRejectAfterApproveReject)
                    filtered = filtered.Where(x => x.Code == existingCode);
                else
                    filtered = filtered.Where(x => x.Code == "Rejected" || x.Code == "Approved" || x.Code == existingCode);

                return filtered;
            }


            #endregion

            #region Highlight functions

            public static Highligh GetFundInPaymentHighligh(FundInPayment f)
            {
                if (f.PaymentStatusCode == "Pending")
                    return Highligh.Warning;
                return Highligh.None;
            }


            #endregion





        } 
    }
}