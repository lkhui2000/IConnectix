namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "PaymentAccountFundOutDailySummary")]
    [MetadataType(typeof(MetaPaymentAccountFundOutDailySummary))]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    [AllowInsert(false)]
    public partial class PaymentAccountFundOutDailySummary
    {
        public override string ToString()
        {
            return string.Format("{0:(ddd) yyyy-MM-dd}", this.TransactionDate);
        }
    }


    namespace Metadata
    {
        //[ReadOnly(true)]
        [DisplayColumn("TransactionDate", "TransactionDate", true)]
        public abstract class MetaPaymentAccountFundOutDailySummary
        {

            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From1MonthAgo
                , FilterHintParams.DateRangeMonthRange, 2
                , FilterHintParams.DateRangeRequired, true
                )]
            [DisplayFormat(DataFormatString = "{0:(ddd) yyyy-MM-dd}")]
            [Display(Order = 100000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TransactionDate")]
            public System.DateTime TransactionDate { get; set; }




            [Display(Order = 200000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "PaymentAccount")]
            public virtual PaymentAccount PaymentAccount { get; set; }
            public int PaymentAccountID { get; set; }




            [Display(Order = 300000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }





            [CurrencyFormat]
            [Display(Order = 400000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalDoneAmount")]
            public decimal TotalDoneAmount { get; set; }


            [CurrencyFormat]
            [Display(Order = 500000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalDoneFee")]
            public decimal TotalDoneFee { get; set; }



            [Display(Order = 600000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalDoneRecord")]
            public long TotalDoneRecord { get; set; }


            [CurrencyFormat]
            [Display(Order = 700000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalApprovedAmount")]
            public decimal TotalApprovedAmount { get; set; }


            [CurrencyFormat]
            [Display(Order = 800000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalApprovedFee")]
            public decimal TotalApprovedFee { get; set; }


            [Display(Order = 900000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalApprovedRecord")]
            public long TotalApprovedRecord { get; set; }


            [HideColumnIn(PageTemplate.List)]
            [CurrencyFormat]
            [Display(Order = 1000000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalPendingAmount")]
            public decimal TotalPendingAmount { get; set; }



            [Display(Order = 1100000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalPendingRecord")]
            public long TotalPendingRecord { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [CurrencyFormat]
            [Display(Order = 1200000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalCanceledAmount")]
            public decimal TotalCanceledAmount { get; set; }



            [Display(Order = 1300000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalCanceledRecord")]
            public long TotalCanceledRecord { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [CurrencyFormat]
            [Display(Order = 1400000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalFailedAmount")]
            public decimal TotalFailedAmount { get; set; }



            [Display(Order = 1500000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalFailedRecord")]
            public long TotalFailedRecord { get; set; }



            [HideColumnIn(PageTemplate.List)]
            [CurrencyFormat]
            [Display(Order = 1600000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalRejectedAmount")]
            public decimal TotalRejectedAmount { get; set; }



            [Display(Order = 1700000, ResourceType = typeof(Resources.PaymentAccountFundOutDailySummaryResource), Name = "TotalRejectedRecord")]
            public long TotalRejectedRecord { get; set; }



            [FilterUIHint("Hidden")]
            public virtual Date Date { get; set; }
            //[ScaffoldColumn(false)]
            public int DateID { get; set; }




            [ScaffoldColumn(false)]
            public int MonthID { get; set; }

        }
    }
}