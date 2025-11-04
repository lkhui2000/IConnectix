namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using DynamicData;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;



    [LocalizeDisplayName(ResourceType = typeof(Resources.SiteDepositDailySummaryResource), Name = "SiteDepositDailySummary")]
    [MetadataType(typeof(MetaSiteDepositDailySummary))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    public partial class SiteDepositDailySummary
    {
    }



    namespace Metadata
    {

        [DisplayColumn("TransactionDate", "TransactionDate", true)]
        public abstract class MetaSiteDepositDailySummary
        {
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From1MonthAgo
                , FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 2
                )]
            [DisplayFormat(DataFormatString = "{0:(ddd) yyyy-MM-dd}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteDepositDailySummaryResource), Name = "TransactionDate")]
            public System.DateTime TransactionDate { get; set; }



            [FilterUIHint("ForeignKey")]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteDepositDailySummaryResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }





            [ObserveFilters("Site")]
            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(MetaSiteDepositDailySummary)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterForeignKeyPopulation_Currency"
                )]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteDepositDailySummaryResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }



            [ObserveFilters("Site")]
            [FilterUIHint("ForeignKey", null
                , FilterHintParams.ForeignKeyPopulationFilterType, typeof(MetaSiteDepositDailySummary)
                , FilterHintParams.ForeignKeyPopulationFilterFunctionName, "FilterForeignKeyPopulation_PaymentAccount"
                )]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteDepositDailySummaryResource), Name = "PaymentAccount")]
            public virtual PaymentAccount PaymentAccount { get; set; }
            public int PaymentAccountID { get; set; }




            [CurrencyFormat]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteDepositDailySummaryResource), Name = "TotalAmount")]
            public decimal TotalAmount { get; set; }




            [CurrencyFormat]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteDepositDailySummaryResource), Name = "TotalFee")]
            public decimal TotalFee { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.SiteDepositDailySummaryResource), Name = "TotalRecord")]
            public long TotalRecord { get; set; }




            [ScaffoldColumn(false)]
            public int DateID { get; set; }




            [ScaffoldColumn(false)]
            public Nullable<int> MonthID { get; set; }



            #region FilterForeignKeyPopulation functions






            public static IQueryable<PaymentAccount> FilterForeignKeyPopulation_PaymentAccount(IQueryable<PaymentAccount> query, PaymentAccount paymentAccount, List<IObservable> subjects)
            {
                var filtered = query;

                var site = subjects.GetObservableValue<Site>("Site");
                if(site != null ){
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }

                return filtered;
            }


            public static IQueryable<Currency> FilterForeignKeyPopulation_Currency(IQueryable<Currency> query, Currency currency, List<IObservable> subjects)
            {
                var filtered = query;

                var site = subjects.GetObservableValue<Site>("Site");
                if (site != null)
                {
                    filtered = filtered.Where(x => x.Sites.Any(y => y.Name == site.Name));
                }

                return filtered;
            }

            #endregion




            public static void ooooo(ObservableQueryableFilterUserControl subject, ObservableQueryableFilterUserControl observer)
            {

            }
        }
    }
}