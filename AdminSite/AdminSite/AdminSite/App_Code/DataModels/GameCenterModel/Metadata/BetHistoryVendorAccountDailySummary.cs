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


    [LocalizeDisplayName(ResourceType = typeof(Resources.BetHistoryVendorAccountDailySummaryResource), Name = "BetHistoryVendorAccountDailySummary")]
    [MetadataType(typeof(MetaBetHistoryVendorAccountDailySummary))]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    [AllowInsert(false)]

    public partial class BetHistoryVendorAccountDailySummary
    {
        public override string ToString()
        {
            return base.ToString();
        }
    }

    namespace Metadata
    {

        [ReadOnly(true)]
        [DisplayColumn("TransactionDate", "DateID", true)]
        public abstract class MetaBetHistoryVendorAccountDailySummary
        {

            #region Properties


            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From1MonthAgo
                , FilterHintParams.DateRangeMonthRange, 2
                , FilterHintParams.DateRangeRequired, true
                )]
            [DisplayFormat(DataFormatString = "{0:(ddd) yyyy-MM-dd}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.BetHistoryVendorAccountDailySummaryResource), Name = "TransactionDate")]
            public System.DateTime TransactionDate { get; set; }




            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(MetaBetHistoryVendorAccountDailySummary)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterVendorAccounts"
                )]
            [Display(Order = 2000000, ResourceType = typeof(Resources.BetHistoryVendorAccountDailySummaryResource), Name = "VendorAccount")]
            public virtual VendorAccount VendorAccount { get; set; }
            public string VendorAccountName { get; set; }




            [Display(Order = 3000000, ResourceType = typeof(Resources.BetHistoryVendorAccountDailySummaryResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }




            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 4000000, ResourceType = typeof(Resources.BetHistoryVendorAccountDailySummaryResource), Name = "BetAmount")]
            public decimal BetAmount { get; set; }




            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000000, ResourceType = typeof(Resources.BetHistoryVendorAccountDailySummaryResource), Name = "WonLoss")]
            public decimal WonLoss { get; set; }




            //[FilterUIHint("NumberRange")]
            [Display(Order = 6000000, ResourceType = typeof(Resources.BetHistoryVendorAccountDailySummaryResource), Name = "TotalRecord")]
            public long TotalRecord { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [FilterUIHint("Hidden")]
            public int MonthID { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [FilterUIHint("Hidden")]
            public int DateID { get; set; }

            
            #endregion

            #region ForeignKey Filter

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


            #endregion

        }
    }
}