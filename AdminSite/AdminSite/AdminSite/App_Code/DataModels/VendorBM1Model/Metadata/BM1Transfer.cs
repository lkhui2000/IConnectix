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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "Transfer")]
    [MetadataType(typeof(Metadata.MetaBM1Transfer))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1Transfer
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBM1Transfer
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "RefID")]
            public string RefID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "TransferType")]
            public virtual BM1TransferType TransferType1 { get; set; }
            public int TransferType { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BM1Resource), Name = "Amount")]
            public decimal Amount { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BM1Resource), Name = "Result")]
            public string result { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "UserName")]
            [Display(Order = 6000, ResourceType = typeof(Resources.BM1Resource), Name = "Member")]
            public virtual BM1Member Member { get; set; }
            public int MemberID { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7000, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BM1Resource), Name = "CreatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string CreatedBy { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.BM1Resource), Name = "UpdatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string UpdatedBy { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.BM1Resource), Name = "ErrorCode")]
            public virtual BM1Error_List Error_List { get; set; }
            public Nullable<int> ErrorCode { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.BM1Resource), Name = "ErrorText")]
            public string ErrorText { get; set; }

           
            
            
        }
    }
}