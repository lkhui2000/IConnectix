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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "LogReturnException")]
    [MetadataType(typeof(Metadata.MetadataBMLogReturnException))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMLogReturnException
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBMLogReturnException
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 1002, ResourceType = typeof(Resources.BMResource), Name = "ErrorCode")]
            public virtual BMError_List Error_List { get; set; }
            public Nullable<int> ErrorCode { get; set; }

            [Display(Order = 1003, ResourceType = typeof(Resources.BMResource), Name = "Target")]
            public string Target { get; set; }

            [Display(Order = 1004, ResourceType = typeof(Resources.BMResource), Name = "Message")]
            public string Message { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1005, ResourceType = typeof(Resources.BMResource), Name = "Action")]
            public string Action { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1006, ResourceType = typeof(Resources.BMResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 1007, ResourceType = typeof(Resources.BMResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1008, ResourceType = typeof(Resources.BMResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1009, ResourceType = typeof(Resources.BMResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            
        }
    }
}