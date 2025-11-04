namespace DataModels.VendorIMKENOModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IMKENOResource), Name = "IMKENOBetHistory")]
    [MetadataType(typeof(Metadata.MetaBetHistory))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class IMKENOBetHistory
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaBetHistory
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public virtual IMKENOAccount Account { get; set; }
            public string AccountName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 47000, ResourceType = typeof(Resources.IBCResource), Name = "BetDetail")]
            public string JObject { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 48000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public System.DateTime CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 49000, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 50000, ResourceType = typeof(Resources.IBCResource), Name = "version_key")]
            public byte[] VersionKey { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual IMKENOMember Member { get; set; }
            public string AccID { get; set; }

            [FilterUIHint("WhereLong")]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "trans_id")]
            public Nullable<long> TicketID { get; set; }

            [FilterUIHint("DateRange")]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt}(+08:00) ")]
            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 9000, ResourceType = typeof(Resources.ASGResource), Name = "bet_time")]
            public Nullable<System.DateTime> BetTime { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.IMKENOResource), Name = "GameType")]
            public virtual IMKENOMarketCode MarketCode { get; set; }
            public string GameCode { get; set; }
            public string Market { get; set; }

            [Display(Order = 29000, ResourceType = typeof(Resources.IMKENOResource), Name = "DrawNumber")]
            public string DrawNumber { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.IBCResource), Name = "BetType")]
            public string BetType { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.IMKENOResource), Name = "BetChoice")]
            [HideColumnIn(PageTemplate.List)]
            public string BetChoice { get; set; }

            [CurrencyFormat]
            [Display(Order = 7800, ResourceType = typeof(Resources.IMKENOResource), Name = "BetUnit")]
            public Nullable<decimal> BetUnit { get; set; }

            [Display(Order = 7900, ResourceType = typeof(Resources.IMKENOResource), Name = "BetCount")]
            public Nullable<int> BetCount { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 8000, ResourceType = typeof(Resources.IBCResource), Name = "stake")]
            public Nullable<decimal> BetAmount { get; set; }

            [Display(Order = 31000, ResourceType = typeof(Resources.IMKENOResource), Name = "Result")]
            public string Result { get; set; }

            [FilterUIHint("DateRange")]
            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 14000, ResourceType = typeof(Resources.IBCResource), Name = "winlost_datetime")]
            public Nullable<System.DateTime> ResultTime { get; set; }

            [Display(Order = 37000, ResourceType = typeof(Resources.IBCResource), Name = "odds")]
            [HideColumnIn(PageTemplate.List)]
            public Nullable<decimal> Odds { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
            public virtual IMKENOCurrency Currency1 { get; set; }
            public string Currency { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 11000, ResourceType = typeof(Resources.IBCResource), Name = "winlost_amount")]
            public Nullable<decimal> WinLoss { get; set; }

            [Display(Order = 38000, ResourceType = typeof(Resources.IMKENOResource), Name = "BetIP")]
            [HideColumnIn(PageTemplate.List)]
            public string BetIP { get; set; }

            [Display(Order = 28000, ResourceType = typeof(Resources.IMKENOResource), Name = "Cancelled")]
            public Nullable<bool> Cancelled { get; set; }

            [Display(Order = 39000, ResourceType = typeof(Resources.IMKENOResource), Name = "Channel")]
            [HideColumnIn(PageTemplate.List)]
            public string Channel { get; set; }
        }
    }
}