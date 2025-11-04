namespace DataModels.VendorAGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "MemberBalance")]
    [MetadataType(typeof(Metadata.MetaAGMemberBalance))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class MemberBalance { }

    namespace Metadata
    {
        public abstract class MetaAGMemberBalance
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "BalanceID")]
            public long BalanceID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "ReferenceID")]
            public string ReferenceID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "MemberID")]
            public long MemberID { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "BalanceAmount")]
            public Nullable<decimal> BalanceAmount { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "ID")]
            [Display(Order = 9000, ResourceType = typeof(Resources.AGResource), Name = "Member")]
            public virtual Member Member { get; set; }
        }
    }
}