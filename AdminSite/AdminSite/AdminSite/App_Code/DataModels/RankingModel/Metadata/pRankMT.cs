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

    [MetadataType(typeof(Metadata.MetapRankMT))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "RankMaintainSetting")]
    public partial class pRankMT : IAuditable
    {
        public override string ToString()
        {
            return this.pRank.ToString();
        }
    }

    namespace Metadata
    {
        public partial class MetapRankMT
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
            public virtual pRank pRank { get; set; }
            public int RankID { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "DepositAmount")]
            public decimal DepositAmt { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Turnover")]
            public decimal TurnoverAmt { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "MinBetCount")]
            public int BetCount { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "PeriodInDays")]
            public int DaysPeriod { get; set; }
        
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 8000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 9000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }
        }
    }
}
