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

    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
    [MetadataType(typeof(Metadata.MetapRank))]
    public partial class pRank : ICultureNamable, IAuditable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public partial class MetapRank
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
            public int ID { get; set; }
        
            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Name")]
            public string Name { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            public virtual ICollection<Member> Members { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<MemberRanking> MemberRankings { get; set; }
            [ScaffoldColumn(false)]
            public virtual pRaining pRaining { get; set; }
            [ScaffoldColumn(false)]
            public virtual pRankMT pRankMT { get; set; }
            [ScaffoldColumn(false)]
            public virtual pRankUp pRankUp { get; set; }
            [ScaffoldColumn(false)]
            public virtual pRoyaltyPayout pRoyaltyPayout { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<RainingRecord> RainingRecords { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<RoyaltyPayoutGroup> RoyaltyPayoutGroups { get; set; }
        }
    }
}