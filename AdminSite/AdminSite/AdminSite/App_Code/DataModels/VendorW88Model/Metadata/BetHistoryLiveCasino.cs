namespace DataModels.VendorW88Model
{
    using DynamicData.WebControls;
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "BetHistoryLiveCasino")]
    [MetadataType(typeof(Metadata.Meta88BetHistoryLiveCasino))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BetHistoryLiveCasino { }

    namespace Metadata
    {
        public abstract class Meta88BetHistoryLiveCasino
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "BundleID")]
            public string BundleID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "BetID")]
            public string BetID { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "WalletBalance")]
            public Nullable<decimal> WalletBalance { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "BetAmount")]
            public Nullable<decimal> BetAmount { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "WinLoseAmount")]
            public Nullable<decimal> WinLoseAmount { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "GameType")]
            public string GameType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "PlayerHand")]
            public string PlayerHand { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "Platform")]
            public string Platform { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "GameCode")]
            public string GameCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "GameID")]
            public string GameID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "LuckyNum")]
            public string LuckyNum { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88Resource), Name = "GameResult")]
            public string GameResult { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.W88Resource), Name = "Status")]
            public string Status { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.W88Resource), Name = "IsDeleted")]
            public int IsDeleted { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.W88Resource), Name = "TableID")]
            public string TableID { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.W88Resource), Name = "CurrencyID")]
            public long CurrencyID { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.W88Resource), Name = "MemberID")]
            public string MemberID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 22000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 24000, ResourceType = typeof(Resources.W88Resource), Name = "VersionKey")]
            public Nullable<long> VersionKey { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 25000, ResourceType = typeof(Resources.W88Resource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.W88Resource), Name = "Currency")]
            public virtual W88Currency Currency { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 27000, ResourceType = typeof(Resources.W88Resource), Name = "Member")]
            public virtual Member Member { get; set; }
        }
    }
}