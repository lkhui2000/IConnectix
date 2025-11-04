namespace DataModels.VendorBMCModel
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



    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCCasino_BetHistoryResource), Name = "BMCCasino_BetHistory")]
    [MetadataType(typeof(Metadata.MetaBMCCasino_BetHistory))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCCasino_BetHistory
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }


    namespace Metadata
    {

        public abstract class MetaBMCCasino_BetHistory
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "ID")]
            public long ID { get; set; }

            //[FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "GameTable")]
            public virtual BMCGameTable GameTable { get; set; }
            public Nullable<int> tableID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "GameItemNo")]
            public string gameItemNo { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "GameItemID")]
            public Nullable<long> gameItemID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "Member")]
            public string username { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BMCResource), Name = "Context")]
            public string context { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.BMCResource), Name = "Downmoney")]
            public Nullable<decimal> downmoney { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BMCResource), Name = "Prizemoney")]
            public Nullable<decimal> prizemoney { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BMCResource), Name = "WinLose")]
            public Nullable<decimal> WinLose { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.BMCResource), Name = "washmoney")]
            public Nullable<decimal> washmoney { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 11000, ResourceType = typeof(Resources.BMCResource), Name = "adddate")]
            public Nullable<System.DateTime> adddate { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.BMCResource), Name = "ip")]
            public string ip { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.BMCResource), Name = "BetResult")]
            public virtual BMCBetResult BetResult1 { get; set; }
            public Nullable<int> BetResult { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.BMCResource), Name = "BetStatus")]
            public virtual BMCBetStatu BetStatu { get; set; }
            public Nullable<int> gamestate { get; set; }

            [Display(Order = 15000, ResourceType = typeof(Resources.BMCResource), Name = "result1")]
            public string result1 { get; set; }

            [Display(Order = 16000, ResourceType = typeof(Resources.BMCResource), Name = "result2")]
            public string result2 { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "UserName")]
            [Display(Order = 17000, ResourceType = typeof(Resources.BMCResource), Name = "Member")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            public virtual BMCMember Member { get; set; }
            public Nullable<int> MemberID { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.BMCResource), Name = "GameProvider")]
            public virtual BMCGameProvider GameProvider { get; set; }
            public Nullable<int> GameProviderID { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 20000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string CreatedBy { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [Display(Order = 22000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string UpdatedBy { get; set; }

            public byte[] VersionKey { get; set; }

            
            
            
            
        }
    }
}