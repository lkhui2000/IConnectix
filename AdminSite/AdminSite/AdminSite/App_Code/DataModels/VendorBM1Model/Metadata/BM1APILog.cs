namespace DataModels.VendorBM1Model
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "APILog")]
    [MetadataType(typeof(Metadata.MetaBM1APILog))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1APILog
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBM1APILog
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "Method")]
            public string Method { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "MsgSent")]
            public string MsgSent { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BM1Resource), Name = "MsgRecieve")]
            public string MsgRecieve { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.BM1Resource), Name = "UserName")]
            public string UserName { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BM1Resource), Name = "ErrorCode")]
            public virtual BM1Error_List Error_List { get; set; }
            public Nullable<int> ErrorCode { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 7000, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }


            
        }
    }
}