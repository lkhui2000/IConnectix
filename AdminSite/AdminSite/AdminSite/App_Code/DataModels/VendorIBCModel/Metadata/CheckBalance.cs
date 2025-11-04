namespace DataModels.VendorIBCModel
{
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "CheckBalance")]
    [MetadataType(typeof(Metadata.MetaCheckBalance))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class CheckBalance
    {
        public override string ToString()
        {
            return String.Format("{0}", this.CheckBalanceID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("CheckBalanceID", "CheckBalanceID", true)]
        public abstract class MetaCheckBalance
        {
            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long CheckBalanceID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "RefID")]
            public long RefID { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public string VendorMemberID { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "Balance")]
            public Nullable<decimal> Balance { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "Outstanding")]
            public Nullable<decimal> Outstanding { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public Nullable<int> CurrencyID { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "ErrorCode")]
            public virtual ErrorCode ErrorCode { get; set; }
            public Nullable<int> ErrorCodeID { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 8000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }
        }
    }
}