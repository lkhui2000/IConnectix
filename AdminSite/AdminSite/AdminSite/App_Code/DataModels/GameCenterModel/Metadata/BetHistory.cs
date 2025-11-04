namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using DynamicData;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;


    [LocalizeDisplayName(ResourceType = typeof(Resources.BetHistoryResource), Name = "BetHistory")]
    [MetadataType(typeof(MetaBetHistory))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    [AllowNavigation(Authorizations.Admin_Site_BetHistory_ViewBetHistory)]
    public partial class BetHistory
    {
        public override string ToString()
        {
            return string.Format("{0:000000}", this.ID);
        }
    }



    namespace Metadata
    {

        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaBetHistory
        {

            [FilterUIHint("MultipleWhere")]
            [DisplayFormat(DataFormatString = "{0:000000}")]
            [Display(Order = 1000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "ID")]
            public long ID { get; set; }



            [Display(Order = 2000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 3000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "Vendor")]
            public virtual Vendor Vendor { get; set; }
            public string VendorCode { get; set; }



            [ObserveFilters("Site")]
            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(MetaBetHistory)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterForeignKeyPopulation_VendorAccounts"
                )]
            [Display(Order = 4000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "VendorAccount")]
            public virtual VendorAccount VendorAccount { get; set; }
            public string VendorAccountName { get; set; }





            [Display(Order = 5000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }




            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 6000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6500000, ResourceType = typeof(Resources.BetHistoryResource), Name = "RefTableName")]
            public string RefTableName { get; set; }




            [FilterUIHint("MultipleWhere")]
            [Display(Order = 7000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "RefID")]
            public string RefID { get; set; }



            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 8000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "BetAmount", AutoGenerateFilter=false)]
            public Nullable<decimal> BetAmount { get; set; }



            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 9000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "WonLoss", AutoGenerateFilter=false)]
            public Nullable<decimal> WonLoss { get; set; }



            [CurrencyFormat]
            [Display(Order = 9100000, ResourceType = typeof(Resources.BetHistoryResource), Name = "EligibleStakes")]
            public Nullable<decimal> EligibleStakes { get; set; }





            
            [Display(Order = 10000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "BetHistoryStatus")]
            public virtual BetHistoryStatus BetHistoryStatus { get; set; }
            public string BetHistoryStatusCode { get; set; }









            
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From3MonthAgo
                //, FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 6
                , FilterHintParams.DateRangeReferEnvironmentTimezone, true
                , FilterHintParams.DateRangeIncludeTime, true
                )]
            [UIHint("Datetime", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 12000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "BetDate", AutoGenerateFilter=false)]
            public Nullable<System.DateTime> BetDate { get; set; }


            //[DisplayFormat(DataFormatString="{0:yyyy-MM-dd}")]
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From3MonthAgo
                //, FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 6
                , FilterHintParams.DateRangeReferEnvironmentTimezone, true
                , FilterHintParams.DateRangeIncludeTime, true
                )]
            [Display(Order = 12200000, ResourceType = typeof(Resources.BetHistoryResource), Name = "LocalizeBetDate")]
            public Nullable<System.DateTime> LocalizeBetDate { get; set; }



            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From3MonthAgo
                //, FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 6
                , FilterHintParams.DateRangeReferEnvironmentTimezone, true
                , FilterHintParams.DateRangeIncludeTime, true
                )]
            [UIHint("Datetime", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 11250000, ResourceType = typeof(Resources.BetHistoryResource), Name = "TransactionDate", AutoGenerateFilter=false)]
            public Nullable<System.DateTime> TransactionDate { get; set; }



            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From3MonthAgo
                //, FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 6
                , FilterHintParams.DateRangeReferEnvironmentTimezone, true
                , FilterHintParams.DateRangeIncludeTime, true
                )]

            [Display(Order = 12300000, ResourceType = typeof(Resources.BetHistoryResource), Name = "LocalizeTransactiondate")]
            public Nullable<System.DateTime> LocalizeTransactiondate { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12400000, ResourceType = typeof(Resources.BetHistoryResource), Name = "BetCount")]
            public Nullable<int> BetCount { get; set; }

            




            [ScaffoldColumn(false)]
            [Display(Order = 13000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "RecordType", AutoGenerateFilter=false)]
            public virtual RecordType RecordType { get; set; }
            public string RecordTypeCode { get; set; }


            
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14500000, ResourceType = typeof(Resources.BetHistoryResource), Name = "Product")]
            public virtual Product Product { get; set; }
            public string ProductCode { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.BetHistoryResource), Name = "Version")]
            public byte[] Version { get; set; }

            
            
            
            
            
            
            [ScaffoldColumn(false)]
            public Nullable<int> DateID { get; set; }


            [ScaffoldColumn(false)]
            public Nullable<int> MonthID { get; set; }

            #region FilterForeignKeyPopulation functions




            public static IQueryable<VendorAccount> FilterForeignKeyPopulation_VendorAccounts(IQueryable<VendorAccount> query, VendorAccount account, List<IObservable> subjects)
            {
                var filtered = query;

                filtered = filtered.Where(x => x.VendorCode != "HOST" || x.IsGameAccount == true);

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }

                return filtered;
            }


            #endregion
        }
    }
}