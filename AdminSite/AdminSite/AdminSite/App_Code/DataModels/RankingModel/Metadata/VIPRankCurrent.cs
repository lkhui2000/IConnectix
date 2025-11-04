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

    [MetadataType(typeof(Metadata.MetaVIPRankCurrent))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "VIPRankCurrent")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class VIPRankCurrent
    {
        
        //public override string ToString()
        //{
        //}
         
    }

    namespace Metadata
    {
        public partial class MetaVIPRankCurrent
        {
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "MemberID")]
            public int MemberID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1500, ResourceType = typeof(Resources.RankingResource), Name = "MemberCode")]
            public string MemberCode { get; set; }

            [Display(Order = 1700, ResourceType = typeof(Resources.RankingResource), Name = "CurrentRank")]
            public string RankName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 1800, ResourceType = typeof(Resources.RankingResource), Name = "CurrentRank")]
            public Nullable<int> CurrentRank { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "RankChangeDT")]
            public Nullable<System.DateTime> RankChangeDT { get; set; }

            [Display(Order = 2500, ResourceType = typeof(Resources.RankingResource), Name = "DepositAmtRTD")]
            public Nullable<decimal> DepositAmtRTD { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "DepositAmtLTD")]
            public Nullable<decimal> DepositAmtLTD { get; set; }

            [Display(Order = 3500, ResourceType = typeof(Resources.RankingResource), Name = "TurnoverAmtRTD")]
            public Nullable<decimal> TurnoverAmtRTD { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "TurnoverAmtLTD")]
            public Nullable<decimal> TurnoverAmtLTD { get; set; }

            [Display(Order = 4500, ResourceType = typeof(Resources.RankingResource), Name = "WinLossRTD")]
            public Nullable<decimal> WinLossRTD { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "WinLossLTD")]
            public Nullable<decimal> WinLossLTD { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "BetCountWeek")]
            public Nullable<int> BetCountWeek { get; set; }

            [Display(Order = 6500, ResourceType = typeof(Resources.RankingResource), Name = "BetCountMonth")]
            public Nullable<int> BetCountMonth { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "RankingDaysRTD")]
            public Nullable<int> RankingDaysRTD { get; set; }

            [Display(Order = 7500, ResourceType = typeof(Resources.RankingResource), Name = "RankingDaysLTD")]
            public Nullable<int> RankingDaysLTD { get; set; }
        }
    }
}