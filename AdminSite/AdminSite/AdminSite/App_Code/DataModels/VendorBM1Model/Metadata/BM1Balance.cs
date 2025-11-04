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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "Balance")]
    [MetadataType(typeof(Metadata.MetaBM1Balance))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1Balance
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBM1Balance
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "RefID")]
            public string RefID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "Amount")]
            public decimal Amount { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "UserName")]
            [Display(Order = 4000, ResourceType = typeof(Resources.BM1Resource), Name = "Member")]
            public virtual BM1Member Member { get; set; }
            public int MemberID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BM1Resource), Name = "ErrorCode")]
            public virtual BM1Error_List Error_List { get; set; }
            public int ErrorCode { get; set; }

             [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 6000, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            
            
        }
    }
}