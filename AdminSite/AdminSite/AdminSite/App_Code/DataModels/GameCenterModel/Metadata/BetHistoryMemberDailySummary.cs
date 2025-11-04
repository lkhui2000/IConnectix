namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Data.Entity;
    using DynamicData;
    using DynamicData.WebControls;


    [MetadataType(typeof(Metadata.MetaBetHistoryMemberDailySummary))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "BetHistoryMemberDailySummary")]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class BetHistoryMemberDailySummary
    {
        public override string ToString()
        {
            return string.Format("{0:(ddd) yyyy-MM-dd} - ( {1} ) {2}", this.TransactionDate, this.Site, this.Member);
        }

        public static IQueryable<VendorAccount> FilterVendorAccounts(IQueryable<VendorAccount> query, VendorAccount account, List<IObservable> subjects)
        {
            var filtered = query;

            filtered = filtered.Where(x => x.VendorCode != "HOST");

            var site = subjects.SingleOrDefault(x => x.SubjectColumn.Name == "Site");
            if (site != null)
            {
                var siteSelected = site.GetSubjectValue<Site>();
                if (siteSelected != null)
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == siteSelected.Name));
            }

            return filtered;
        }
    }

    namespace Metadata
    {
        [ReadOnly(true)]
        [DisplayColumn("TransactionDate", "DateID", true)]
        public abstract class MetaBetHistoryMemberDailySummary
        {
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From3MonthAgo
                , FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 4
                )]
            [DisplayFormat(DataFormatString = "{0:(ddd) yyyy-MM-dd}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }




            [Display(Order = 2000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }



            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "Member", AutoGenerateFilter = false)]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }




            [Display(Order = 4000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }



            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(BetHistoryMemberDailySummary)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterVendorAccounts"
                )]
            [Display(Order = 5000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "VendorAccount")]
            public virtual VendorAccount VendorAccount { get; set; }
            public string VendorAccountName { get; set; }





            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 6000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "BetAmount")]
            public decimal BetAmount { get; set; }



            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 7000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "WonLoss")]
            public decimal WonLoss { get; set; }



            [Display(Order = 8000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "WonLossCount")]
            public int WonLossCount { get; set; }



            [FilterUIHint("NumberRange")]
            [Display(Order = 8000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "TotalRecord")]
            public long TotalRecord { get; set; }



            [CurrencyFormat]
            [Display(Order = 9000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "EligibleStakes")]
            public decimal EligibleStakes { get; set; }




            [CurrencyFormat]
            [Display(Order = 10000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "Pending")]
            public decimal Pending { get; set; }


            [Display(Order = 11000, ResourceType = typeof(Resources.BetHistoryMemberDailySummaryResource), Name = "PendingCount")]
            public int PendingCount { get; set; }
    


            [FilterUIHint("Hidden")]
            public int DateID { get; set; }


            [FilterUIHint("Hidden")]
            public int MonthID { get; set; }


            [ScaffoldColumn(false)]
            public virtual BetHistorySiteDailySummary BetHistorySiteDailySummary { get; set; }


        }
    }
}