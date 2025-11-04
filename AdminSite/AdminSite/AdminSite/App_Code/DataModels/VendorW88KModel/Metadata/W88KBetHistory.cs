namespace DataModels.VendorW88KModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88KResource), Name = "W88KBetHistory")]
    [MetadataType(typeof(Metadata.MetaW88KBetHistory))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class W88KBetHistory { }

    namespace Metadata
    {
        public abstract class MetaW88KBetHistory
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88KResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88KResource), Name = "BetID")]
            public string BetID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88KResource), Name = "BetNo")]
            public string BetNo { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88KResource), Name = "DrawID")]
            public string DrawID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88KResource), Name = "DrawNo")]
            public string DrawNo { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88KResource), Name = "BetTime")]
            public Nullable<System.DateTime> BetTime { get; set; }

            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88KResource), Name = "ActionTime")]
            public Nullable<System.DateTime> ActionTime { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.W88KResource), Name = "BetType")]
            public string BetType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88KResource), Name = "MemberType")]
            public string MemberType { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.W88KResource), Name = "AreaName")]
            public string AreaName { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.W88KResource), Name = "GameType")]
            public string GameType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.W88KResource), Name = "BetContent")]
            public string BetContent { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.W88KResource), Name = "BetAmount")]
            public Nullable<decimal> BetAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88KResource), Name = "Odds")]
            public string Odds { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.W88KResource), Name = "IsWin")]
            public Nullable<int> IsWin { get; set; }

            [Display(Order = 16000, ResourceType = typeof(Resources.W88KResource), Name = "WinAmount")]
            public Nullable<decimal> WinAmount { get; set; }

            [Display(Order = 17000, ResourceType = typeof(Resources.W88KResource), Name = "Status")]
            public string Status { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.W88KResource), Name = "IsDeleted")]
            public int IsDeleted { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.W88KResource), Name = "MemberID")]
            public string MemberID { get; set; }

            [Display(Order = 20000, ResourceType = typeof(Resources.W88KResource), Name = "CurrencyID")]
            public Nullable<long> CurrencyID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.W88KResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 22000, ResourceType = typeof(Resources.W88KResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.W88KResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 24000, ResourceType = typeof(Resources.W88KResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 25000, ResourceType = typeof(Resources.W88KResource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 26000, ResourceType = typeof(Resources.W88KResource), Name = "OS")]
            public string OS { get; set; }

            [Display(Order = 27000, ResourceType = typeof(Resources.W88KResource), Name = "Currency")]
            public virtual W88KCurrency Currency { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 28000, ResourceType = typeof(Resources.W88KResource), Name = "Member")]
            public virtual W88KMember Member { get; set; }
        }
    }
}