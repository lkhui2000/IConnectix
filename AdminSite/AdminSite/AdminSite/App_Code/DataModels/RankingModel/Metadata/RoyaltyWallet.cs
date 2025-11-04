namespace DataModels.RankingModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;

    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "RoyaltyWallet")]
    [MetadataType(typeof(Metadata.MetaRoyaltyWallet))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    public partial class RoyaltyWallet
    {
        public override string ToString()
        {
            return String.Format("{0:0000000}", this.MemberID);
        }
    }

    namespace Metadata
    {
        public partial class MetaRoyaltyWallet
        {
            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "MemberID")]
            public int MemberID { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 1500, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual Member Member { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "ShareholderAmt")]
            public Nullable<decimal> ShareholderAmt { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "WishlistAmt")]
            public Nullable<decimal> WishlistAmt { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "RainyAmt")]
            public Nullable<decimal> RainyAmt { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }
        }
    }
}