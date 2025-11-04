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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "LogReturnException")]
    [MetadataType(typeof(Metadata.MetaBMCLogReturnException))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCLogReturnException
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBMCLogReturnException
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "ErrorCode")]
            public virtual BMCError_List Error_List { get; set; }
            public Nullable<int> ErrorCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "Target")]
            public string Target { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "Message")]
            public string Message { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "Action")]
            public string Action { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 7000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            
        }
    }
}