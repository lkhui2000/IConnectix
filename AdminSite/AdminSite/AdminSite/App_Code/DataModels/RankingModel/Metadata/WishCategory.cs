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

    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "WishCategory")]
    [MetadataType(typeof(Metadata.MetaWishCategory))]
    public partial class WishCategory : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public partial class MetaWishCategory
        {
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Name")]
            public string Name { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }

            public virtual ICollection<pWishList> pWishLists { get; set; }
        }
    }
}