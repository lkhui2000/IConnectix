namespace DataModels.VendorBMModel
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


    [LocalizeDisplayName(ResourceType = typeof(Resources.BMBetHistory_LotteryResource), Name = "BMBetHistory_Lottery")]
    [MetadataType(typeof(Metadata.MetadataBMBetHistory_Lottery))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMBetHistory_Lottery
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBMBetHistory_Lottery
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1001, ResourceType = typeof(Resources.BMResource), Name = "OpenCode")]
            public string OpenCode { get; set; }

            [Display(Order = 1002, ResourceType = typeof(Resources.BMResource), Name = "Bet_ID")]
            public string Bet_ID { get; set; }

            //[FilterUIHint("Contains")]
            [Display(Order = 1003, ResourceType = typeof(Resources.BMResource), Name = "Member")]
            public string UserName { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1004, ResourceType = typeof(Resources.BMResource), Name = "Sys_Name")]
            public string Sys_Name { get; set; }

            [Display(Order = 1005, ResourceType = typeof(Resources.BMResource), Name = "Ball_Name")]
            public string Ball_Name { get; set; }

            [Display(Order = 1006, ResourceType = typeof(Resources.BMResource), Name = "Down_Amount")]
            public Nullable<decimal> Down_Amount { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 1007, ResourceType = typeof(Resources.BMResource), Name = "Down_Date")]
            public System.DateTime Down_Date { get; set; }

            [Display(Order = 1008, ResourceType = typeof(Resources.BMResource), Name = "Context")]
            public string Context { get; set; }

            [Display(Order = 1009, ResourceType = typeof(Resources.BMResource), Name = "Ball_Rate")]
            public Nullable<decimal> Ball_Rate { get; set; }

            [Display(Order = 1010, ResourceType = typeof(Resources.BMResource), Name = "CanWinMoney")]
            public Nullable<decimal> CanWinMoney { get; set; }

            [Display(Order = 1011, ResourceType = typeof(Resources.BMResource), Name = "Result")]
            public virtual BMBetResult BetResult { get; set; }
            public Nullable<int> Result { get; set; }

            [Display(Order = 1012, ResourceType = typeof(Resources.BMResource), Name = "IPAddress")]
            public string IPAddress { get; set; }

            [Display(Order = 1013, ResourceType = typeof(Resources.BMResource), Name = "XMoney")]
            public Nullable<decimal> XMoney { get; set; }

            [Display(Order = 1014, ResourceType = typeof(Resources.BMResource), Name = "OpenResult")]
            public string OpenResult { get; set; }

            [Display(Order = 1015, ResourceType = typeof(Resources.BMResource), Name = "tid")]
            public string tid { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "UserName")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 1016, ResourceType = typeof(Resources.BMResource), Name = "Member")]
            public virtual BMMember Member { get; set; }
            public Nullable<int> MemberID { get; set; }

            [Display(Order = 1017, ResourceType = typeof(Resources.BMResource), Name = "GameProvider")]
            public virtual BMGameProvider GameProvider { get; set; }
            public Nullable<int> GameProviderID { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1017, ResourceType = typeof(Resources.BMResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1018, ResourceType = typeof(Resources.BMResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1019, ResourceType = typeof(Resources.BMResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1003, ResourceType = typeof(Resources.BMResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1020, ResourceType = typeof(Resources.BMResource), Name = "ErrorCode")]
            public virtual BMError_List Error_List { get; set; }
            public Nullable<int> ErrorCode { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1021, ResourceType = typeof(Resources.BMResource), Name = "ErrorText")]
            public string ErrorText { get; set; }

            
            public byte[] VersionKey { get; set; }

            
            
            
        }
    }

}