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

    [MetadataType(typeof(Metadata.MetaMemberRanking))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "MemberRanking")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class MemberRanking
    {
        public override string ToString()
        {
            return this.pRank.ToString();
        }
    }

    namespace Metadata
    {
        public partial class MetaMemberRanking
        {
            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "MemberID")]
            public int MemberID { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 1500, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual Member Member { get; set; }

            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "RankChangeDT")]
            public Nullable<System.DateTime> RankChangeDT { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
            public virtual pRank pRank { get; set; }
            public Nullable<int> CurrentRankID { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "DepositAmtRTD")]
            public Nullable<decimal> DepositAmtRTD { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "DepositAmtLTD")]
            public Nullable<decimal> DepositAmtLTD { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5500, ResourceType = typeof(Resources.RankingResource), Name = "DepositAmtMT")]
            public Nullable<decimal> DepositAmtMT { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "TurnoverAmtRTD")]
            public Nullable<decimal> TurnoverAmtRTD { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "TurnoverAmtLTD")]
            public Nullable<decimal> TurnoverAmtLTD { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 7500, ResourceType = typeof(Resources.RankingResource), Name = "TurnoverAmtMT")]
            public Nullable<decimal> TurnoverAmtMT { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 8000, ResourceType = typeof(Resources.RankingResource), Name = "WinLossRTD")]
            public Nullable<decimal> WinLossRTD { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 9000, ResourceType = typeof(Resources.RankingResource), Name = "WinLossLTD")]
            public Nullable<decimal> WinLossLTD { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 9500, ResourceType = typeof(Resources.RankingResource), Name = "WinLossMT")]
            public Nullable<decimal> WinLossMT { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.RankingResource), Name = "BetCountWeek")]
            public Nullable<int> BetCountWeek { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.RankingResource), Name = "BetCountMonth")]
            public Nullable<int> BetCountMonth { get; set; }

            [Display(Order = 11500, ResourceType = typeof(Resources.RankingResource), Name = "BetCountMT")]
            public Nullable<int> BetCountMT { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.RankingResource), Name = "RankingDaysRTD")]
            public Nullable<int> RankingDaysRTD { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.RankingResource), Name = "RankingDaysLTD")]
            public Nullable<int> RankingDaysLTD { get; set; }

            [Display(Order = 13500, ResourceType = typeof(Resources.RankingResource), Name = "RankingCalcDate")]
            public Nullable<System.DateTime> RankingCalcDate { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.RankingResource), Name = "Maintain")]
            public Nullable<bool> MT_FG { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }
        }
    }
}
