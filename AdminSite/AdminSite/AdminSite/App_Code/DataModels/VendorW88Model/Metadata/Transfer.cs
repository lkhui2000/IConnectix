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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "Transfer")]
    [MetadataType(typeof(Metadata.Meta88Transfer))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class Transfer { }

    namespace Metadata
    {
        public abstract class Meta88Transfer
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "RefID")]
            public string RefID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "Type")]
            public string Type { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "Amount")]
            public decimal Amount { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "BeforeAmount")]
            public Nullable<decimal> BeforeAmount { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "AfterAmount")]
            public Nullable<decimal> AfterAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "ExchangeRate")]
            public Nullable<decimal> ExchangeRate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "TrxID")]
            public Nullable<long> TrxID { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "MemberID")]
            public string MemberID { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "ErrorID")]
            public long ErrorID { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 15000, ResourceType = typeof(Resources.W88Resource), Name = "Error")]
            public virtual Error Error { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 16000, ResourceType = typeof(Resources.W88Resource), Name = "Member")]
            public virtual Member Member { get; set; }
        }
    }
}