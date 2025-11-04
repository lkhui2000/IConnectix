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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "BetHistorySlot")]
    [MetadataType(typeof(Metadata.Meta88BetHistorySlot))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BetHistorySlot { }

    namespace Metadata
    {
        public abstract class Meta88BetHistorySlot
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "TransactionID")]
            public string TransactionID { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "TransactionDate")]
            public Nullable<System.DateTime> TransactionDate { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "WalletBalance")]
            public Nullable<decimal> WalletBalance { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "BetAmount")]
            public Nullable<decimal> BetAmount { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "WinLoseAmount")]
            public Nullable<decimal> WinLoseAmount { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "GameName")]
            public string GameName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "GameType")]
            public string GameType { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "GameProviderID")]
            public Nullable<long> GameProviderID { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "MemberID")]
            public string MemberID { get; set; }
            
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "Platform")]
            public string Platform { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "ReturnAmount")]
            public Nullable<decimal> ReturnAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "JackpotCon")]
            public Nullable<decimal> JackpotCon { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88Resource), Name = "JackpotWin")]
            public Nullable<decimal> JackpotWin { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.W88Resource), Name = "TrxID")]
            public string TrxID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.W88Resource), Name = "AccountID")]
            public Nullable<long> AccountID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.W88Resource), Name = "IsDeleted")]
            public int IsDeleted { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 19000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 22000, ResourceType = typeof(Resources.W88Resource), Name = "VersionKey")]
            public Nullable<long> VersionKey { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.W88Resource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 24000, ResourceType = typeof(Resources.W88Resource), Name = "Account")]
            public virtual Account Account { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.W88Resource), Name = "GameProvider")]
            public virtual GameProvider GameProvider { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 26000, ResourceType = typeof(Resources.W88Resource), Name = "Member")]
            public virtual Member Member { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Details)]
            [Display(Order = 27000, ResourceType = typeof(Resources.W88Resource), Name = "ChangesAmount")]
            public Nullable<decimal> ChangesAmount { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Details)]
            [Display(Order = 28000, ResourceType = typeof(Resources.W88Resource), Name = "EndBalanceAmount")]
            public Nullable<decimal> EndBalanceAmount { get; set; }
        }
    }
}