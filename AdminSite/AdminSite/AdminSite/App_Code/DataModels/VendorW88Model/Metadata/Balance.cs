namespace DataModels.VendorW88Model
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "Balance")]
    [MetadataType(typeof(Metadata.Meta88Balance))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class Balance { }

    namespace Metadata
    {
        public abstract class Meta88Balance
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "RefID")]
            public string RefID { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "Amount")]
            public Nullable<decimal> Amount { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "MemberID")]
            public string MemberID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "ErrorID")]
            public long ErrorID { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "Error")]
            public virtual Error Error { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "Member")]
            public virtual Member Member { get; set; }
        }
    }
}