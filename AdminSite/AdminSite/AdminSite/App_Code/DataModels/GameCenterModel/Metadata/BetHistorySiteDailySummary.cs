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


    [LocalizeDisplayName(ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "BetHistorySiteDailySummary")]
    [MetadataType(typeof(MetaBetHistorySiteDailySummary))]
    public partial class BetHistorySiteDailySummary
    {
        public override string ToString()
        {
            return base.ToString();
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
        public abstract class MetaBetHistorySiteDailySummary
        {
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From1MonthAgo
                , FilterHintParams.DateRangeMonthRange, 2
                , FilterHintParams.DateRangeRequired, true
                )]
            [DisplayFormat(DataFormatString = "{0:(ddd) yyyy-MM-dd}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "TransactionDate", AutoGenerateFilter=true)]
            public Nullable<System.DateTime> TransactionDate { get; set; }




            [Display(Order = 2000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }






            [Display(Order = 4000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }



            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(BetHistorySiteDailySummary)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterVendorAccounts"
                )]
            [Display(Order = 5000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "VendorAccount")]
            public virtual VendorAccount VendorAccount { get; set; }
            public string VendorAccountName { get; set; }






            [CurrencyFormat]
            [Display(Order = 6000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "BetAmount")]
            public decimal BetAmount { get; set; }


            [CurrencyFormat]
            [Display(Order = 7000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "WonLoss")]
            public decimal WonLoss { get; set; }


            [CurrencyFormat]
            [Display(Order = 7000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "EligibleStakes")]
            public decimal EligibleStakes { get; set; }


            [CurrencyFormat]
            [Display(Order = 7000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "Pending")]
            public decimal Pending { get; set; }


            [Display(Order = 8000, ResourceType = typeof(Resources.BetHistorySiteDailySummaryResource), Name = "TotalRecord")]
            public long TotalRecord { get; set; }






            [HideColumnIn(PageTemplate.List)]
            [FilterUIHint("Hidden")]
            public int DateID { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [FilterUIHint("Hidden")]
            public int MonthID { get; set; }
            


            public virtual ICollection<BetHistoryMemberDailySummary> BetHistoryMemberDailySummaries { get; set; }
            
        }
    }
}
