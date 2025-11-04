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
    using NotAClue.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaAvailableWishList))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "AvailableWishList")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class AvailableWishList
    {
        /*
        public override string ToString()
        {
        }
         */
    }

    namespace Metadata
    {
        public partial class MetaAvailableWishList
        {
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "MemberID")]
            public int MemberID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1500, ResourceType = typeof(Resources.RankingResource), Name = "MemberCode")]
            public string MemberCode { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "AvailableAmount")]
            public Nullable<decimal> AvailableAmount { get; set; }

            [Display(Order = 2500, ResourceType = typeof(Resources.RankingResource), Name = "CurrentWalletAmount")]
            public Nullable<decimal> CurrentWalletAmount { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "CurrentMonthCalculated")]
            public Nullable<decimal> CurrentMonthCalculated { get; set; }
        }
    }
}