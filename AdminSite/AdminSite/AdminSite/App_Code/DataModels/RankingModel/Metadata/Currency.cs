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

    [LocalizeDisplayName(ResourceType = typeof(Resources.CurrencyResource), Name = "Currency")]
    [MetadataType(typeof(Metadata.MetaCurrency))]
    public partial class Currency : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public partial class MetaCurrency
        {
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.CurrencyResource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.CurrencyResource), Name = "Name")]
            public string Name { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.CurrencyResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<pRoyaltyPayout> pRoyaltyPayouts { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<RainingRecord> RainingRecords { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<RoyaltyPayout> RoyaltyPayouts { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<RoyaltyPayoutRecord> RoyaltyPayoutRecords { get; set; }
        }
    }
}