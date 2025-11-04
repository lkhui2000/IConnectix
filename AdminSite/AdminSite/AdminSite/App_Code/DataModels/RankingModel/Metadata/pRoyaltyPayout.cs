namespace DataModels.RankingModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System.Linq;
    using DynamicData;

    [MetadataType(typeof(Metadata.MetapRoyaltyPayout))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "ShareholderPayoutSetting")]
    public partial class pRoyaltyPayout : IAuditable
    {
        public override string ToString()
        {
            return this.pRank.ToString();
        }
    }

    namespace Metadata
    {
        public partial class MetapRoyaltyPayout
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
            public virtual pRank pRank { get; set; }
            public int RankID { get; set; }

            [Display(Order = 1200, ResourceType = typeof(Resources.RankingResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [Display(Order = 1400, ResourceType = typeof(Resources.RankingResource), Name = "ProfitPerc")]
            public decimal ProfitPerc { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Active")]
            public bool ActiveFG { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }
        }
    }
}
