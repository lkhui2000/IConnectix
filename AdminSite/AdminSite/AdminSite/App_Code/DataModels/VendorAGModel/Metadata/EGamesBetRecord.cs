namespace DataModels.VendorAGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "EGamesBetRecord")]
    [MetadataType(typeof(Metadata.MetaAGEGamesBetRecord))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class EGamesBetRecord { }

    namespace Metadata
    {
        public abstract class MetaAGEGamesBetRecord
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "RecordID")]
            public long RecordID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "MainBillNo")]
            public string MainBillNo { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "BillNo")]
            public string BillNo { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(-04:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "BetTime")]
            public Nullable<System.DateTime> BetTime { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "BeforeCredit")]
            public Nullable<decimal> BeforeCredit { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "BetAmount")]
            public Nullable<decimal> BetAmount { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "ValidBetAmount")]
            public Nullable<decimal> ValidBetAmount { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.AGResource), Name = "NetAmount")]
            public Nullable<decimal> NetAmount { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.AGResource), Name = "GameType")]
            public string GameType { get; set; }
            
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.AGResource), Name = "AgentCode")]
            public string AgentCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.AGResource), Name = "GameCode")]
            public string GameCode { get; set; }
                        
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.AGResource), Name = "Flag")]
            public Nullable<int> Flag { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.AGResource), Name = "PlayType")]
            public Nullable<int> PlayType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.AGResource), Name = "TableCode")]
            public string TableCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.AGResource), Name = "LoginIP")]
            public string LoginIP { get; set; }

            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(-04:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.AGResource), Name = "RecalcuTime")]
            public Nullable<System.DateTime> RecalcuTime { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.AGResource), Name = "PlatformType")]
            public string PlatformType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.AGResource), Name = "Remark")]
            public string Remark { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 19000, ResourceType = typeof(Resources.AGResource), Name = "Round")]
            public string Round { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.AGResource), Name = "SlotType")]
            public Nullable<int> SlotType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.AGResource), Name = "Result")]
            public string Result { get; set; }
            
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 22000, ResourceType = typeof(Resources.AGResource), Name = "DeviceType")]
            public Nullable<int> DeviceType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.AGResource), Name = "BetAmountBase")]
            public Nullable<decimal> BetAmountBase { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 24000, ResourceType = typeof(Resources.AGResource), Name = "BetAmountBonus")]
            public Nullable<decimal> BetAmountBonus { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 25000, ResourceType = typeof(Resources.AGResource), Name = "NetAmountBase")]
            public Nullable<decimal> NetAmountBase { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 26000, ResourceType = typeof(Resources.AGResource), Name = "NetAmountBonus")]
            public Nullable<decimal> NetAmountBonus { get; set; }

            [Display(Order = 27000, ResourceType = typeof(Resources.AGResource), Name = "MemberID")]
            public long MemberID { get; set; }

            [Display(Order = 28000, ResourceType = typeof(Resources.AGResource), Name = "CurrencyID")]
            public long CurrencyID { get; set; }

            [Display(Order = 29000, ResourceType = typeof(Resources.AGResource), Name = "FileID")]
            public long FileID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 30000, ResourceType = typeof(Resources.AGResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 31000, ResourceType = typeof(Resources.AGResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 32000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 33000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 34000, ResourceType = typeof(Resources.AGResource), Name = "Version")]
            public int Version { get; set; }

            [Display(Order = 35000, ResourceType = typeof(Resources.AGResource), Name = "BetFile")]
            public virtual BetFile BetFile { get; set; }

            [Display(Order = 36000, ResourceType = typeof(Resources.AGResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 37000, ResourceType = typeof(Resources.AGResource), Name = "Member")]
            public virtual Member Member { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 38000, ResourceType = typeof(Resources.AGResource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }
        }
    }
}