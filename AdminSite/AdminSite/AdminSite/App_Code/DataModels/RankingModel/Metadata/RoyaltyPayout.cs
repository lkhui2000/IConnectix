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

    [MetadataType(typeof(Metadata.MetaRoyaltyPayout))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "ShareholderPayout")]
    [AllowUpdate(false)]
    public partial class RoyaltyPayout
    {
        public override string ToString()
        {
            return String.Format("{0:0000000}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]

        public partial class MetaRoyaltyPayout
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Description")]
            public string Description { get; set; }

            [UIHint("Date", null
                , UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "PayoutDate")]
            public System.DateTime PayoutDate { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.MemberResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "ProfitPerc")]
            public decimal ProfitPerc { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "CompanyProfit")]
            public decimal NetProfitAmt { get; set; }

            public virtual ICollection<RoyaltyPayoutGroup> RoyaltyPayoutGroups { get; set; }
        }
    }
}
