namespace DataModels.RankingModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(Metadata.MetaWishListEventRecordView))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "WishListEventRecord")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class WishListEventRecordView : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public partial class MetaWishListEventRecordView
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "ID")]
            public int ID { get; set; }

            [ScaffoldColumn(false)]
            public string ItemID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Code")]
            public string ItemCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2500, ResourceType = typeof(Resources.RankingResource), Name = "Name")]
            public string Name { get; set; }

            [ScaffoldColumn(false)]
            [UIHint("Names")]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Names")]
            public string Names { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "MemberName")]
            public string MemberName { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "MemberEmail")]
            public string MemberEmail { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "MemberContact")]
            public string MemberContact { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedDate")]
            public Nullable<DateTime> CreatedDate { get; set; }
        }
    }
}