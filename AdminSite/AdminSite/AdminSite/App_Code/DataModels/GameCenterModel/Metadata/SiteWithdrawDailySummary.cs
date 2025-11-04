namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.SiteWithdrawDailySummaryResource), Name = "SiteWithdrawDailySummary")]
    [MetadataType(typeof(MetaSiteWithdrawDailySummary))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    public partial class SiteWithdrawDailySummary
    {
    }



    namespace Metadata
    {

        [DisplayColumn("TransactionDate", "TransactionDate", true)]
        public abstract class MetaSiteWithdrawDailySummary
        {

            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From1MonthAgo
                , FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 2
                )]
            [DisplayFormat(DataFormatString = "{0:(ddd) yyyy-MM-dd}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteWithdrawDailySummaryResource), Name = "TransactionDate")]
            public System.DateTime TransactionDate { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.SiteWithdrawDailySummaryResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }





            [Display(Order = 1000, ResourceType = typeof(Resources.SiteWithdrawDailySummaryResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.SiteWithdrawDailySummaryResource), Name = "PaymentAccount")]
            public virtual PaymentAccount PaymentAccount { get; set; }
            public int PaymentAccountID { get; set; }




            [CurrencyFormat]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteWithdrawDailySummaryResource), Name = "TotalAmount")]
            public decimal TotalAmount { get; set; }




            [CurrencyFormat]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteWithdrawDailySummaryResource), Name = "TotalFee")]
            public decimal TotalFee { get; set; }




            [Display(Order = 1000, ResourceType = typeof(Resources.SiteWithdrawDailySummaryResource), Name = "TotalRecord")]
            public long TotalRecord { get; set; }




            [ScaffoldColumn(false)]
            public int DateID { get; set; }




            [ScaffoldColumn(false)]
            public Nullable<int> MonthID { get; set; }
        }
    }
}
