namespace DataModels.GameCenterModel
{

    using DataModels.GameCenterModel.Helper;
    using DynamicData;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web;

    [LocalizeDisplayName(ResourceType = typeof(Resources.FundOutPaymentResource), Name = "FundOutPayment")]
    [MetadataType(typeof(Metadata.MetaFundOutPayment))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowNavigation(Authorizations.Admin_Site_FundOutPayment_ViewFundOutPayment, Authorizations.Admin_Site_FundOutPayment_ApproveRejectFundOutPayment, Authorizations.Admin_Site_FundOutPayment_AfterApproveRejectFundOutPayment)]
    [AllowUpdate(Authorizations.Admin_Site_FundOutPayment_ApproveRejectFundOutPayment, Authorizations.Admin_Site_FundOutPayment_AfterApproveRejectFundOutPayment)]
    public partial class FundOutPayment : IAuditable, IEntityUpdatable
    {
        public override string ToString()
        {
            return String.Format("{0:000000}", this.ID);
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            if (this.PaymentAccountID != null && this.PaymentStatusCode == "Verified" && 1 == 0)
            {
                var success = FundOutPaymentPoster.Post(this.CallSubmitURL);
                if (!success)
                {
                    args.Page.MessageFail(Resources.FundOutPaymentResource.Error_FailedToPost);
                }
            }
        }
    }

    namespace Metadata
    {

        [Highligh(typeof(MetaFundOutPayment), "GetFundOutPaymentHighligh")]
        [EntityUIHint("DetailAndList")]
        [DisplayColumn("ID", "CreatedDate", true)]
        public abstract class MetaFundOutPayment
        {

            #region Properties

            [FilterUIHint("MultipleWhere")]
            [ScaffoldColumn(true)]
            [AllowUpdateColumn(false)]
            [DisplayFormat(DataFormatString = "{0:000000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "ID")]
            public long ID { get; set; }




            //[MyRequired]
            //[ObserveColumns("Site", "PaymentAccount")]
            //[UIHint("ForeignKey", null
            //    , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaFundOutPayment)
            //    , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_PaymentStatus")]
            //[Display(Order = 2000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "PaymentStatus")]
            //public virtual PaymentStatus PaymentStatus { get; set; }
            //public string PaymentStatusCode { get; set; }



            [AllowUpdateColumn(false)]
            [Display(Order = 2000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "Site")]
            public virtual Site Site { get; set; }

            [ScaffoldColumn(false)]
            public string SiteName { get; set; }





            [AllowUpdateColumn(false)]
            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 3000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "Member"
                , AutoGenerateFilter = true)]
            public virtual Member Member { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<int> MemberID { get; set; }




            [AllowUpdateColumn(false)]
            [Display(Order = 3500, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "MemberBankAccount"
                , AutoGenerateFilter = false)]
            public virtual MemberBankAccount MemberBankAccount { get; set; }
            public Nullable<int> MemberBankAccountID { get; set; }




            [ObserveColumns("Site")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaFundOutPayment)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_PaymentAccount")]
            [Display(Order = 3800, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "PaymentAccount")]
            [MyRequiredSelect]
            public virtual PaymentAccount PaymentAccount { get; set; }
            [ScaffoldColumn(false)]
            public Nullable<int> PaymentAccountID { get; set; }




            [ScaffoldColumn(false)]
            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 4000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "Bank")]
            public virtual Bank Bank { get; set; }

            [ScaffoldColumn(false)]
            public string BankCode { get; set; }




            [AllowUpdateColumn(false)]
            [Display(Order = 5000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }

            [ScaffoldColumn(false)]
            public string CurrencyCode { get; set; }










            [AllowUpdateColumn(false)]
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From6MonthAgo
                , FilterHintParams.DateRangeIncludeTime, true
                //, FilterHintParams.DateRangeRequired, true
                //, FilterHintParams.DateRangeMonthRange, 6
                )]
            [UIHint("Datetime", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 8000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }





            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [UIHint("ForeignKeyText", null
                , UIHintParams.ForeignKeyTextPropertyName, "Address")]
            [Display(Order = 9000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "ClientIP", AutoGenerateFilter=false)]
            public virtual IP IP { get; set; }
            public string ClientIP { get; set; }











            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "UID")]
            public Nullable<System.Guid> UID { get; set; }




            [AllowUpdateColumn(false)]
            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "ReturnURLFront")]
            public string ReturnURLFront { get; set; }



            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "ReturnURLBack")]
            public string ReturnURLBack { get; set; }



            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "CallSubmitURL")]
            public string CallSubmitURL { get; set; }





            [CurrencyFormat]
            [Display(Order = 14300, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "Fee")]
            public Nullable<decimal> Fee { get; set; }



            [FilterUIHint("NumberRange")]
            [AllowUpdateColumn(false)]
            [CurrencyFormat]
            [Display(Order = 14400, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }




            [ObserveColumns("Site")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaFundOutPayment)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_PaymentFundOutBankAccount")]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14400, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "PaymentFundOutBankAccount")]
            public virtual PaymentFundOutBankAccount PaymentFundOutBankAccount { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14500, ResourceType = typeof(Resources.FundInPaymentResource), Name = "UpdateRemarks")]
            public string UpdateRemarks { get; set; }



            [MyRequired]
            [ObserveColumns("Site", "PaymentAccount")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaFundOutPayment)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_PaymentStatus")]
            [Display(Order = 14550, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "PaymentStatus")]
            public virtual PaymentStatus PaymentStatus { get; set; }
            public string PaymentStatusCode { get; set; }




            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 15000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 17000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }




            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 18000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }



            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ResultCode, Subject, Details, CreatedBy,CreatedDate"
                , UIHintParams.GridViewShowActionColumns, false
                , UIHintParams.GridViewShowGridHeader, true)]
            [Display(Order = 19000, ResourceType = typeof(Resources.FundOutPaymentResource), Name = "PaymentFundOutCheckResults")]
            public virtual ICollection<PaymentFundOutCheckResult> PaymentFundOutCheckResults { get; set; }



            #endregion



            #region ForeignKeyPopulation functions

            public static IQueryable<PaymentStatus> ForeignKeyPopulation_PaymentStatus(IQueryable<PaymentStatus> query, PaymentStatus paymentStatus, List<IObservable> subjects)
            {
                var filtered = query;

                var paymentAccount = subjects.GetObservableValue<PaymentAccount>("PaymentAccount");
                var existingCode = (paymentStatus == null ? "" : paymentStatus.Code);
                var paymentAccountExist = paymentAccount != null;

                var context = HttpContext.Current;
                var approveRejectAfterApproveReject = context.IsCurrentUserInRoles(Authorizations.Admin_Site_FundOutPayment_AfterApproveRejectFundOutPayment);




                if (existingCode.In("Pending", "Verified", "Checked"))
                    filtered = filtered.Where(x => x.Code == "Rejected" || x.Code == "Approved" || x.Code == "Reviewed" || x.Code == existingCode);
                

                if (existingCode.In("Processing", "Reviewed"))
                    filtered = filtered.Where(x => x.Code == "Rejected" || x.Code == "Approved" || x.Code == existingCode);



                if (existingCode.In("Approved", "Rejected", "Done", "Failed", "Canceled") )
                {
                    if(approveRejectAfterApproveReject)
                        filtered = filtered.Where(x => x.Code == "Rejected" || x.Code == "Approved" || x.Code == existingCode);
                    else
                        filtered = filtered.Where(x => x.Code == existingCode);
                }
                    


                return filtered;
            }


            public static IQueryable<PaymentAccount> ForeignKeyPopulation_PaymentAccount(IQueryable<PaymentAccount> query, PaymentAccount paymentAccount, List<IObservable> subjects)
            {
                var filtered = query;

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    var name = site.Name;
                    filtered = filtered.Where(z => z.Sites.Any(x => x.Name == name) && z.SupportFundOut == true);
                }



                //var existingCode = (paymentStatus == null ? "" : paymentStatus.Code);
                //filtered = filtered.Where(x => x.Code == "Rejected" || x.Code == "Approved" || x.Code == existingCode);

                return filtered;
            }


            public static IQueryable<PaymentFundOutBankAccount> ForeignKeyPopulation_PaymentFundOutBankAccount(IQueryable<PaymentFundOutBankAccount> query, PaymentFundOutBankAccount paymentAccount, List<IObservable> subjects)
            {
                var filtered = query;

                int? defaultID = paymentAccount == null ? (int?)null : paymentAccount.ID;


                // Filter only active
                filtered = filtered.Where(z => z.Active == true || z.ID == defaultID);


                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    var name = site.Name;
                    filtered = filtered.Where(z => z.SiteName == name || z.ID == defaultID);
                }

                return filtered;
            }


            #endregion

            #region Highlight functions

            public static Highligh GetFundOutPaymentHighligh(FundOutPayment f)
            {
                if (f.PaymentStatusCode == "Pending")
                    return Highligh.Warning;
                return Highligh.None;
            }


            #endregion










        }
    }
}