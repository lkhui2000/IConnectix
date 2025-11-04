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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "Transfer")]
    [MetadataType(typeof(Metadata.MetadataBMTransfer))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMTransfer
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBMTransfer
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMResource), Name = "RefID")]
            public string RefID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMResource), Name = "TransferType")]
            public virtual BMTransferType TransferType1 { get; set; }
            public int TransferType { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMResource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BMResource), Name = "Result")]
            public string result { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "UserName")]
            [Display(Order = 6000, ResourceType = typeof(Resources.BMResource), Name = "Member")]
            public virtual BMMember Member { get; set; }
            public Nullable<int> MemberID { get; set; }

             [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 6014, ResourceType = typeof(Resources.BMResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7000, ResourceType = typeof(Resources.BMResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7014, ResourceType = typeof(Resources.BMResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 8000, ResourceType = typeof(Resources.BMResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 8014, ResourceType = typeof(Resources.BMResource), Name = "ErrorCode")]
            public virtual BMError_List Error_List { get; set; }
            public Nullable<int> ErrorCode { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BMResource), Name = "ErrorText")]
            public string ErrorText { get; set; }

            
            
            
        }
    }
}