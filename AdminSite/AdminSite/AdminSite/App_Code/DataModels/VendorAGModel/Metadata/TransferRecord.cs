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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "TransferRecord")]
    [MetadataType(typeof(Metadata.MetaAGTransferRecord))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class TransferRecord { }

    namespace Metadata
    {
        public abstract class MetaAGTransferRecord
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "RecordID")]
            public long RecordID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "ID")]
            public string ID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "AgentCode")]
            public string AgentCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "TransferID")]
            public string TransferID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "TradeNo")]
            public string TradeNo { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "PlatformID")]
            public string PlatformID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "PlatformType")]
            public string PlatformType { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 8000, ResourceType = typeof(Resources.AGResource), Name = "TransferType")]
            public string TransferType { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.AGResource), Name = "TransferAmount")]
            public Nullable<decimal> TransferAmount { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.AGResource), Name = "PreviousAmount")]
            public Nullable<decimal> PreviousAmount { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.AGResource), Name = "CurrentAmount")]
            public Nullable<decimal> CurrentAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.AGResource), Name = "ExchangeRate")]
            public Nullable<decimal> ExchangeRate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.AGResource), Name = "IP")]
            public string IP { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.AGResource), Name = "Flag")]
            public Nullable<int> Flag { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(-04:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 15000, ResourceType = typeof(Resources.AGResource), Name = "CreationTime")]
            public Nullable<System.DateTime> CreationTime { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.AGResource), Name = "GameCode")]
            public string GameCode { get; set; }

            [Display(Order = 17000, ResourceType = typeof(Resources.AGResource), Name = "MemberID")]
            public long MemberID { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.AGResource), Name = "CurrencyID")]
            public long CurrencyID { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.AGResource), Name = "FileID")]
            public long FileID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.AGResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.AGResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 22000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 24000, ResourceType = typeof(Resources.AGResource), Name = "Version")]
            public int Version { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.AGResource), Name = "BetFile")]
            public virtual BetFile BetFile { get; set; }

            [Display(Order = 26000, ResourceType = typeof(Resources.AGResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 27000, ResourceType = typeof(Resources.AGResource), Name = "Member")]
            public virtual Member Member { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 28000, ResourceType = typeof(Resources.AGResource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }
        }
    }
}