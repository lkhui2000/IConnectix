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

    [MetadataType(typeof(Metadata.MetaRoyaltyPayoutGroup))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "ShareholderPayoutGroup")]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    public partial class RoyaltyPayoutGroup
    {
        public override string ToString()
        {
            return String.Format("{0:0000000}", this.ID);
        }
    }

    namespace Metadata
    {
        public partial class MetaRoyaltyPayoutGroup
        {
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString = "{0:0000000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "ShareholderPayout")]
            public virtual RoyaltyPayout RoyaltyPayout { get; set; }
            public int PayoutID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
            public virtual pRank pRank { get; set; }
            public int RankID { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "ActiveMember")]
            public int ActiveMemberCount { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "AmountPerMember")]
            public Nullable<decimal> AmountPerMember { get; set; }

            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "ProfitPerc")]
            public decimal PayoutPerc { get; set; }

            public virtual ICollection<RoyaltyPayoutRecord> RoyaltyPayoutRecords { get; set; }
        }
    }
}
