namespace DataModels.GameCenterModel
{
    using DynamicData;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Data.Entity;
    using System.Web.UI.WebControls;


    [LocalizeDisplayName(ResourceType = typeof(Resources.RebateResource), Name = "Rebate")]
    [MetadataType(typeof(Metadata.MetaRebate))]
    [AllowDelete(false)]
    [AllowInsert(Authorizations.Admin_Site_Rebate_ViewCreateEditRebate)]
    [AllowUpdate(Authorizations.Admin_Site_Rebate_ViewCreateEditRebate)]
    [AllowNavigation(Authorizations.Admin_Site_Rebate_ViewRebate, Authorizations.Admin_Site_Rebate_ViewCreateEditRebate)]
    public partial class Rebate : IAuditable
    {
        public override string ToString()
        {
            return string.Format("{0:00000}", this.ID);
        }

    }

    namespace Metadata
    {


        [CustomValidation(typeof(MetaRebate), "ValidateRebateType")]
        [DisplayColumn("ID", "ID", true)]
        public partial class MetaRebate
        {

            #region Properties 
            

            [Editable(false, AllowInitialValue = false)]
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString = "{0:00000}")]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 1000, ResourceType = typeof(Resources.RebateResource), Name = "ID")]
            public long ID { get; set; }




            //[FilterUIHint("ForeignKeyMultipleSelect", null)]
            [MyRequiredSelect]
            [DisplayFormat(DataFormatString = "{0:00000}")]
            [Display(Order = 2000, ResourceType = typeof(Resources.RebateResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }





            [ObserveColumns("Site")]
            [UIHint("ForeignKeyText", null
                , UIHintParams.ForeignKeyTextPropertyName, "Code"
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaRebate)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_Members")]
            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [MyRequired]
            [Display(Order = 3000, ResourceType = typeof(Resources.RebateResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public Nullable<int> MemberID { get; set; }





            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(MetaRebate)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterForeignKeyPopulation_Currencies")]
            [ObserveFilters("Site", "Member"
                //, OnChangedNotifyFunctionType = typeof(MetaRebate)
                //, OnChangedNotifyFunctionName = "NotifyCurrencyFilter"
                )]
            [ObserveColumns("Site", "Member"
                //, OnChangedNotifyFunctionType = typeof(MetaRebate)
                //, OnChangedNotifyFunctionName = "NotifyCurrency"
                )]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaRebate)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_Currencies"
                )]
            [MyRequiredSelect]
            [Display(Order = 4000, ResourceType = typeof(Resources.AdjustmentResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }





            [MyRequiredSelect]
            [Display(Order = 5000, ResourceType = typeof(Resources.RebateResource), Name = "RebateType")]
            public virtual RebateType RebateType { get; set; }
            public string RebateTypeCode { get; set; }





            
            [ObserveFilters("Site")]
            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(MetaRebate)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterForeignKeyPopulation_VendorAccounts"
                )]
            [ObserveColumns("Site"
                //, OnChangedNotifyFunctionType = typeof(MetaRebate)
                //, OnChangedNotifyFunctionName = "SiteChangedNotifyVendorAccount"
                )]
            [ObserveColumns("RebateType"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "RebateTypeChangedNotification")]
            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyEditNotSetMeansAll, true
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaRebate)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_VendorAccounts")]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5500, ResourceType = typeof(Resources.RebateResource), Name = "VendorAccount")]
            public virtual VendorAccount VendorAccount { get; set; }
            public string VendorAccountName { get; set; }





            [ObserveColumns("RebateType"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "RebateTypeChangedNotification")]
            [UIHint("Date", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.RebateResource), Name = "DateFrom")]
            public Nullable<System.DateTime> DateFrom { get; set; }





            [ObserveColumns("RebateType"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "RebateTypeChangedNotification")]
            [UIHint("Date", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.RebateResource), Name = "DateTo")]
            public Nullable<System.DateTime> DateTo { get; set; }




            [ObserveColumns("RebateType"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "RebateTypeChangedNotification")]
            [ObserveColumns("Site", "Currency", "Member", "RebateType", "DateFrom", "DateTo", "VendorAccount"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "NotifyAmountEligible")]
            [CurrencyFormat]
            [UIHint("Decimal", null, UIHintParams.TextIsReadOnly, true)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.RebateResource), Name = "AmountEligible")]
            public Nullable<decimal> AmountEligible { get; set; }







            [ObserveColumns("RebateType"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "RebateTypeChangedNotification")]
            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8500, ResourceType = typeof(Resources.RebateResource), Name = "Rate")]
            public Nullable<decimal> Rate { get; set; }






            [ObserveColumns("RebateType"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "RebateTypeChangedNotification")]
            [ObserveColumns("AmountEligible", "Rate"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "NotifyAmountAutoCalculated")]
            [UIHint("Decimal", null
                , UIHintParams.TextIsReadOnly, true
                )]
            [CurrencyFormat]
            [HideColumnIn(PageTemplate.List)]
            [AllowUpdateColumn(false)]
            [Display(Order = 9000, ResourceType = typeof(Resources.RebateResource), Name = "AmountAutoCalculated")]
            public Nullable<decimal> AmountAutoCalculated { get; set; }





            [ObserveColumns("AmountAutoCalculated"
                , OnChangedNotifyFunctionType = typeof(MetaRebate)
                , OnChangedNotifyFunctionName = "NotifyAmountGiven")]
            [MyRequired]
            //[DefaultValue(0)]
            [CurrencyFormat]
            [Display(Order = 10000, ResourceType = typeof(Resources.RebateResource), Name = "AmountGiven")]
            public Nullable<decimal> AmountGiven { get; set; }





            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.RebateResource), Name = "Remarks")]
            public string Remarks { get; set; }





            [UIHint("ForeignKey", null
                , UIHintParams.ForeignKeyPopulationFilterType, typeof(MetaRebate)
                , UIHintParams.ForeignKeyPopulationFilterFunctionName, "ForeignKeyPopulation_RebateStatus")]
            [Display(Order = 12000, ResourceType = typeof(Resources.RebateResource), Name = "RebateStatus")]
            public virtual RebateStatus RebateStatus { get; set; }

            [MyRequiredSelect]
            [Display(Order = 12000, ResourceType = typeof(Resources.RebateResource), Name = "RebateStatus")]
            public string RebateStatusCode { get; set; }





            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 13000, ResourceType = typeof(Resources.RebateResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }





            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit)]
            [Display(Order = 14000, ResourceType = typeof(Resources.RebateResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }





            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.RebateResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }




            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.RebateResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }



            #endregion



            #region ForeignKeyPopulation functions

            public static IQueryable<Member> ForeignKeyPopulation_Members(IQueryable<Member> query, Member member, List<IObservable> subjects)
            {
                var filtered = query;

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    filtered = filtered.Where(x => x.SiteName == site.Name);
                }

                return filtered;
            }

            public static IQueryable<Currency> ForeignKeyPopulation_Currencies(IQueryable<Currency> query, Currency currency, List<IObservable> subjects)
            {
                var filtered = query;


                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null) {
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }


                var member = subjects.GetObservableValue<Member>("Member");
                if (member != null) {
                    filtered = filtered.Where(x => x.Code == member.CurrencyCode);
                }


                return filtered;

            }

            public static IQueryable<VendorAccount> ForeignKeyPopulation_VendorAccounts(IQueryable<VendorAccount> query, VendorAccount account, List<IObservable> subjects)
            {
                var filtered = query;

                filtered = filtered.Where(x => x.VendorCode != "HOST");

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }

                return filtered;
            }

            public static IQueryable<RebateStatus> ForeignKeyPopulation_RebateStatus(IQueryable<RebateStatus> query, RebateStatus original, List<IObservable> observingSubjects)
            {
                if (original == null) return query.Where(x => x.Code != "Rejected");

                if (original.Code.In("Approved", "Rejected"))
                    return query.Where(x => x.Code == original.Code);

                return query;
            }

            
            #endregion



            #region FilterForeignKeyPopulation functions

            public static IQueryable<Currency> FilterForeignKeyPopulation_Currencies(IQueryable<Currency> query, Currency currency, List<IObservable> subjects)
            {
                var filtered = query;

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }

                var members = subjects.GetObservableValues<Member>("Member");
                if (members != null && members.Count() > 0)
                {

                    var currencies = members.ToList().ConvertAll(x => x.CurrencyCode).Distinct().ToList();
                    currencies.ForEach(y =>
                    {
                        filtered = filtered.Where(x => x.Code == y);
                    });
                }


                //var member = subjects.SingleOrDefault(x => x.SubjectColumn.Name == "Member");

                //if (member.SubjectValue == null) return filtered;

                //var members = (member.SubjectValue as IEnumerable<object>).Cast<Member>();

                //if (member != null && members != null && members.Count() > 0)
                //{
                //    var currencyCodes = members.ToList().ConvertAll(x => x.CurrencyCode);
                //    currencyCodes.ForEach(y =>
                //    {
                //        filtered = filtered.Where(x => x.Code == y);
                //    });
                //}

                return filtered;

            }


            public static IQueryable<VendorAccount> FilterForeignKeyPopulation_VendorAccounts(IQueryable<VendorAccount> query, VendorAccount account, List<IObservable> subjects)
            {
                var filtered = query;

                filtered = filtered.Where(x => x.VendorCode != "HOST");

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }

                return filtered;
            }


            #endregion



            #region Notification functions


            //public static void NotifyCurrency(ObservableFieldTemplateUserControl subject, ObservableFieldTemplateUserControl observer)
            //{
            //}

            //public static void NotifyCurrencyFilter(ObservableQueryableFilterUserControl subject, ObservableQueryableFilterUserControl observer)
            //{
                
            //}

            public static void NotifyAmountEligible(ObservableFieldTemplateUserControl subject, ObservableFieldTemplateUserControl observer)
            {
                if (observer.ObserveSubjects.Any(x => (x.SubjectValue == null && x.SubjectColumn.Name != "VendorAccount"))) return;

                var rebateType = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "RebateType").GetSubjectValue<RebateType>();
                if (rebateType.Code == "FreeRebate")
                {
                    if (observer.SubjectValue != null)
                        observer.SubjectValue = 0;
                    return;
                }

                var dateFrom = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "DateFrom").GetSubjectValue<DateTime>();
                var dateTo = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "DateTo").GetSubjectValue<DateTime>();
                if (dateFrom > dateTo)
                {
                    observer.SubjectValue = 0;
                    return;
                }

                var site = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "Site").GetSubjectValue<Site>();
                var member = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "Member").GetSubjectValue<Member>();
                var currency = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "Currency").GetSubjectValue<Currency>();
                var vendorAccount = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "VendorAccount").GetSubjectValue<VendorAccount>();

                using (var c = new GameCenterModel.BackOfficeGameCenterDataContext())
                {
                    var relateds = c.BetHistoryMemberDailySummaries
                        .Where(b => b.SiteName == site.Name
                                   && b.MemberID == member.ID
                                   && b.CurrencyCode == currency.Code
                                   && b.TransactionDate >= dateFrom
                                   && b.TransactionDate <= dateTo);

                    if (vendorAccount != null)
                        relateds = relateds.Where(x => x.VendorAccountName == vendorAccount.Name);

                    var amount = relateds.Sum(x => (rebateType.Code == "TurnoverRebate") ? x.BetAmount : (rebateType.Code == "WonLossRebate" ? x.WonLoss : 0));

                    observer.SubjectValue = amount;
                }

            }

            public static void NotifyAmountAutoCalculated(ObservableFieldTemplateUserControl subject, ObservableFieldTemplateUserControl observer)
            {
                if (observer.ObserveSubjects.Any(x => (x.SubjectValue == null))) return;

                var rate = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "Rate").GetSubjectValue<decimal>();
                var eligibleAmount = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "AmountEligible").GetSubjectValue<decimal>();

                observer.SubjectValue = rate * Math.Abs(eligibleAmount);
            }

            public static void NotifyAmountGiven(IObservableFieldTemplateUserControl subject, ObservableFieldTemplateUserControl observer)
            {
                if (observer.ObserveSubjects.Any(x => (x.SubjectValue == null))) return;

                var amountAutoCalculated = observer.ObserveSubjects.Find(x => x.SubjectColumn.Name == "AmountAutoCalculated").GetSubjectValue<decimal>();
                observer.SubjectValue = amountAutoCalculated;
            }

            public static void RebateTypeChangedNotification(ObservableFieldTemplateUserControl subject, ObservableFieldTemplateUserControl observer)
            {
                var type = subject.GetSubjectValue<RebateType>();

                var disableControl = (type == null || type.Code == "FreeRebate");

                (observer.DataControl as WebControl).Enabled = !disableControl;
            }

            //public static void SiteChangedNotifyVendorAccount(ObservableFieldTemplateUserControl subject, ObservableFieldTemplateUserControl observer)
            //{
            //}



            #endregion


            #region Validations
            public static ValidationResult ValidateRebateType(Rebate rebate, ValidationContext context)
            {
                if (rebate.RebateTypeCode == "TurnoverRebate" || rebate.RebateTypeCode == "WonLossRebate")
                {
                    var missingFields = new List<string>();
                    if (rebate.DateFrom == null) missingFields.Add("DateFrom");
                    if (rebate.DateTo == null) missingFields.Add("DateTo");
                    if (rebate.Rate == null) missingFields.Add("Rate");

                    if (missingFields.Count > 0)
                        return new ValidationResult(Resources.RebateResource.Validation_NonFreeRebateFillUpNotComplete, missingFields);

                    if (rebate.DateFrom > rebate.DateTo)
                        return new ValidationResult(Resources.RebateResource.Validation_DateFromLatestThanDateTo, new List<string>() { "DateFrom", "DateTo" });

                }
                return ValidationResult.Success;
            }

            #endregion


        }
    }
}
