namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using DynamicData;
    using System.Linq;
    using System.Data.Entity;
    using System.Web.DynamicData;
    using DataModels.GameCenterModel.Validators;
    using System.Web.UI.WebControls;
    using DynamicData.WebControls;
    using System.Web;


    [LocalizeDisplayName(ResourceType = typeof(Resources.AdjustmentResource), Name = "Adjustment")]
    [MetadataType(typeof(Metadata.MetaAdjustment))]
    [AllowDelete(false)]
    [AllowInsert(Authorizations.Admin_Site_Adjustment_CreateAdjustment)]
    [AllowUpdate(Authorizations.Admin_Site_Adjustment_ApproveRejectAdjustment)]
    public partial class Adjustment : IAuditable
    {
        public override string ToString()
        {
            return string.Format("{0:00000}", this.ID);
        }

        public static IQueryable<Member> FilterMembers(IQueryable<Member> query, Member member, List<IObservable> subjects)
        {
            var filtered = query;
            var siteControl = subjects.SingleOrDefault(x => x.SubjectColumn.Name == "Site");
            var site = siteControl.GetSubjectValue<Site>();
            if (site != null)
                filtered = filtered.Where(x => x.SiteName == site.Name);

            return filtered;
        }

        public static IQueryable<Currency> FilterCurrencies(IQueryable<Currency> query, Currency currency, List<IObservable> subjects)
        {
            var filtered = query;

            var site = subjects.SingleOrDefault(x => x.SubjectColumn.Name == "Site");
            if (site != null && site.GetSubjectValue<Site>() != null) {
                var siteName = site.GetSubjectValue<Site>().Name;
                filtered = filtered.Where(x => x.Sites.Any(y => y.Name == siteName));
            }


            var member = subjects.SingleOrDefault(x => x.SubjectColumn.Name == "Member");
            if (member != null && member.GetSubjectValue<Member>() != null) {
                var currencyCode = member.GetSubjectValue<Member>().CurrencyCode;
                filtered = filtered.Where(x => x.Code == currencyCode);
            }

            return filtered;

        }

        public static IQueryable<AdjustmentStatus> AdjustmentStatusSelectionFilter(IQueryable<AdjustmentStatus> query, AdjustmentStatus original, List<IObservable> observingSubjects)
        {
            var context = HttpContext.Current;
            //

            if (original == null) {
                var q = query.Where(x => x.Code != "Rejected");
                if (!context.IsCurrentUserInRoles(Authorizations.Admin_Site_Adjustment_ApproveRejectAdjustment)) {
                    q = q.Where(x => x.Code != "Approved");
                }
                return q;
            }
                

            if (original.Code.In("Approved", "Rejected"))
                return query.Where(x => x.Code == original.Code);

            return query;
        }

        public static IQueryable<RefTable> RefTableSelectionFilter(IQueryable<RefTable> query, RefTable original, List<IObservable> observingSubjects)
        {
            var filtered = query;
            filtered = filtered.Where(x => new string[] { "Adjustment", "MemberTransfer", "FundInPayment", "FundOutPayment" }.Any(y => y == x.Name));
            return filtered;
        }

        public static void NotifyCurrency(IObservableFieldTemplateUserControl subject, ObservableFieldTemplateUserControl observer)
        {
            //var control = observer.DataControl as WebControl;
            //control.Enabled = subject.SubjectValue != null; 
        }


        public static ValidationResult ValidateRefTableRefID(Adjustment adjustment, ValidationContext context)
        {

            if (String.IsNullOrEmpty(adjustment.RefTableName) && adjustment.RefID == null)
                return ValidationResult.Success;

            if (!string.IsNullOrEmpty(adjustment.RefTableName) && adjustment.RefID == null)
                return new ValidationResult(Resources.AdjustmentResource.Validation_ValidateRefTableNotNullRefIDNull, new List<string>() { "RefID" });

            if (string.IsNullOrEmpty(adjustment.RefTableName) && adjustment.RefID != null)
                return new ValidationResult(Resources.AdjustmentResource.Validation_ValidateRefIDNotNullRefTableNull, new List<string>() { "RefTable" });


            if (!VerifyRefTableRefID(adjustment.RefTableName, adjustment.RefID.Value))
                return new ValidationResult(Resources.AdjustmentResource.Validation_ValidateRefIDNotFound, new List<string>() { "RefID" });

            return ValidationResult.Success;

        }

        private static bool VerifyRefTableRefID(string refTableName, long refID)
        {
            //Global.MetaModels
            var model = Global.MetaModels["GameCenter"];
            var refTable = model.GetTable("RefTables").GetTableObject(refTableName) as RefTable;
            var table = model.GetTable(refTable.PluralizeName);
            return table.GetTableObject(refID.ToString()) != null;
        }


        




    }



    namespace Metadata
    {

        [CustomValidation(typeof(Adjustment), "ValidateRefTableRefID")]
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaAdjustment
        {
            [FilterUIHint("MultipleWhere")]
            [Editable(false, AllowInitialValue = false)]
            [HideColumnIn(PageTemplate.Insert)]
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString = "{0:00000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.AdjustmentResource), Name = "ID")]
            public long ID { get; set; }



            
            [Display(Order = 2000, ResourceType = typeof(Resources.AdjustmentResource), Name = "Site")]
            public virtual Site Site { get; set; }

            [MyRequiredSelect]
            [Display(Order = 2000, ResourceType = typeof(Resources.AdjustmentResource), Name = "Site")]
            public string SiteName { get; set; }




            [MyRequired]
            [ObserveColumns("Site")]
            [UIHint("ForeignKeyText", null
                , UIHintParams.ForeignKeyTextPropertyName, "Code"
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(Adjustment)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "FilterMembers")]
            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 3000, ResourceType = typeof(Resources.AdjustmentResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public Nullable<int> MemberID { get; set; }




            [ObserveColumns("Site", "Member"
                , OnChangedNotifyFunctionType=typeof(Adjustment)
                , OnChangedNotifyFunctionName="NotifyCurrency")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(Adjustment)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "FilterCurrencies")]
            [Display(Order = 4000, ResourceType = typeof(Resources.AdjustmentResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }

            [MyRequiredSelect]
            public string CurrencyCode { get; set; }




            [MyRequired]
            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.AdjustmentResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }




            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(Adjustment)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "RefTableSelectionFilter")]
            [Display(Order = 7000, ResourceType = typeof(Resources.AdjustmentResource), Name = "RefTable")]
            public virtual RefTable RefTable { get; set; }
            public string RefTableName { get; set; }



            
            [Display(Order = 8000, ResourceType = typeof(Resources.AdjustmentResource), Name = "RefID")]
            public Nullable<long> RefID { get; set; }




            [Display(Order = 8500, ResourceType = typeof(Resources.AdjustmentResource), Name = "Remarks")]
            public string Remarks { get; set; }




            
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(Adjustment)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "AdjustmentStatusSelectionFilter")]
            [Display(Order = 9000, ResourceType = typeof(Resources.AdjustmentResource), Name = "AdjustmentStatus")]
            public virtual AdjustmentStatus AdjustmentStatus { get; set; }

            [MyRequiredSelect]
            [Display(Order = 9000, ResourceType = typeof(Resources.AdjustmentResource), Name = "AdjustmentStatus")]
            public string AdjustmentStatusCode { get; set; }




            
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From6MonthAgo
                , FilterHintParams.DateRangeReferEnvironmentTimezone, true
                //, FilterHintParams.DateRangeRequired, true
                //, FilterHintParams.DateRangeMonthRange, 2
                )]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 10000, ResourceType = typeof(Resources.AdjustmentResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 11000, ResourceType = typeof(Resources.AdjustmentResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }


            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 12000, ResourceType = typeof(Resources.AdjustmentResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }


            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 13000, ResourceType = typeof(Resources.AdjustmentResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }






        }
    }
}