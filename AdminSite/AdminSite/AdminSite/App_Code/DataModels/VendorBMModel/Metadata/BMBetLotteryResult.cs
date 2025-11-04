namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "BetLotteryResult")]
    [MetadataType(typeof(Metadata.MetadataBMBetLotteryResult))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMBetLotteryResult
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBMBetLotteryResult
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 1001, ResourceType = typeof(Resources.BMResource), Name = "ErrorCode")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<int> ErrorCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1002, ResourceType = typeof(Resources.BMResource), Name = "tid")]
            public Nullable<int> tid { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1003, ResourceType = typeof(Resources.BMResource), Name = "OpenCode")]
            public string OpenCode { get; set; }

            //[FilterUIHint("DateRange")]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 1004, ResourceType = typeof(Resources.BMResource), Name = "btime")]
            public System.DateTime btime { get; set; }

            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 1005, ResourceType = typeof(Resources.BMResource), Name = "sdate")]
            public Nullable<System.DateTime> sdate { get; set; }

            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(+08:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 1006, ResourceType = typeof(Resources.BMResource), Name = "etime")]
            public System.DateTime etime { get; set; }

            [Display(Order = 1007, ResourceType = typeof(Resources.BMResource), Name = "data")]
            public string data { get; set; }

            [Display(Order = 1008, ResourceType = typeof(Resources.BMResource), Name = "Sys_Name")]
            public virtual BMProductLottery ProductLottery { get; set; }
            public Nullable<int> sysid { get; set; }

            [Display(Order = 1009, ResourceType = typeof(Resources.BMResource), Name = "CreatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string CreatedBy { get; set; }

            [Display(Order = 1010, ResourceType = typeof(Resources.BMResource), Name = "CreatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 1011, ResourceType = typeof(Resources.BMResource), Name = "UpdatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string UpdatedBy { get; set; }

            [Display(Order = 1012, ResourceType = typeof(Resources.BMResource), Name = "UpdatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            
        }
    }
}