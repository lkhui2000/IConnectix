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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "APILog")]
    [MetadataType(typeof(Metadata.MetadataBMAPILog))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMAPILog 
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBMAPILog
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BMResource), Name = "Method")]
            public string Method { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMResource), Name = "MsgSent")]
            public string MsgSent { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMResource), Name = "MsgRecieved")]
            public string MsgRecieved { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.BMResource), Name = "UserName")]
            public string UserName { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BMResource), Name = "ErrorCode")]
            public Nullable<int> ErrorCode { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7000, ResourceType = typeof(Resources.BMResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreateDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 8000, ResourceType = typeof(Resources.BMResource), Name = "CreatedBy")]
            public string CreateBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 9000, ResourceType = typeof(Resources.BMResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdateDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 10000, ResourceType = typeof(Resources.BMResource), Name = "UpdatedBy")]
            public string UpdateBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 6500, ResourceType = typeof(Resources.BMResource), Name = "Error_List")]
            public virtual BMError_List Error_List { get; set; }
        }
    }
}