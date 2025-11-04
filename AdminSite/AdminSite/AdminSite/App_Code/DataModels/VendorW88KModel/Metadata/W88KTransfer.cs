namespace DataModels.VendorW88KModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88KResource), Name = "W88KTransfer")]
    [MetadataType(typeof(Metadata.MetaW88KTransfer))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class W88KTransfer { }

    namespace Metadata
    {
        public abstract class MetaW88KTransfer
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88KResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88KResource), Name = "RefID")]
            public string RefID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88KResource), Name = "TrxID")]
            public string TrxID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88KResource), Name = "Type")]
            public string Type { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.W88KResource), Name = "Amount")]
            public decimal Amount { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.W88KResource), Name = "BeforeAmount")]
            public Nullable<decimal> BeforeAmount { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.W88KResource), Name = "AfterAmount")]
            public Nullable<decimal> AfterAmount { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88KResource), Name = "Rate")]
            public Nullable<decimal> Rate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88KResource), Name = "IsForced")]
            public int IsForced { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.W88KResource), Name = "MemberID")]
            public string MemberID { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.W88KResource), Name = "CurrencyID")]
            public long CurrencyID { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.W88KResource), Name = "ErrorID")]
            public long ErrorID { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88KResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88KResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.W88KResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.W88KResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 17000, ResourceType = typeof(Resources.W88KResource), Name = "Currency")]
            public virtual W88KCurrency Currency { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.W88KResource), Name = "Error")]
            public virtual W88KError Error { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 19000, ResourceType = typeof(Resources.W88KResource), Name = "Member")]
            public virtual W88KMember Member { get; set; }
        }
    }
}