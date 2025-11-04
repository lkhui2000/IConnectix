using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SuperKingdom.Models
{
    public class RankingViewModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Names { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
    }

    public class RankingProgressViewModel
    {
        public int MemberID { get; set; }
        public Nullable<int> RankID { get; set; }
        public decimal Deposit_CurrentAmt { get; set; }
        public Nullable<decimal> Deposit_TargetAmt { get; set; }
        public Nullable<decimal> Deposit_LeftAmt { get; set; }
        public Nullable<decimal> Deposit_Percentage { get; set; }
        public decimal Turnover_CurrentAmt { get; set; }
        public Nullable<decimal> Turnover_TargetAmt { get; set; }
        public Nullable<decimal> Turnover_LeftAmt { get; set; }
        public Nullable<decimal> Turnover_Percentage { get; set; }
        public int LiveRank_CurrentValue { get; set; }
        public Nullable<int> LiveRank_TargetValue { get; set; }
        public Nullable<int> LiveRank_LeftValue { get; set; }
        public Nullable<decimal> LiveRank_Percentage { get; set; }
        public int WeekBetCount_CurrentValue { get; set; }
        public Nullable<int> WeekBetCount_TargetValue { get; set; }
        public Nullable<int> WeekBetCount_LeftValue { get; set; }
        public Nullable<decimal> WeekBetCount_Percentage { get; set; }
        public int MonthBetCount_CurrentValue { get; set; }
        public Nullable<int> MonthBetCount_TargetValue { get; set; }
        public Nullable<int> MonthBetCount_LeftValue { get; set; }
        public Nullable<decimal> MonthBetCount_Percentage { get; set; }
        public int IsRankEnableMonthBetCount { get; set; }
    }

    public class RankingProgress2ViewModel
    {
        public int MemberID { get; set; }
        public Nullable<int> RankID { get; set; }
        public decimal Deposit_CurrentAmt { get; set; }
        public Nullable<decimal> Deposit_TargetAmt { get; set; }
        public Nullable<decimal> Deposit_LeftAmt { get; set; }
        public Nullable<decimal> Deposit_Percentage { get; set; }
        public decimal Turnover_CurrentAmt { get; set; }
        public Nullable<decimal> Turnover_TargetAmt { get; set; }
        public Nullable<decimal> Turnover_LeftAmt { get; set; }
        public Nullable<decimal> Turnover_Percentage { get; set; }
        public int LiveRank_CurrentValue { get; set; }
        public Nullable<int> LiveRank_TargetValue { get; set; }
        public Nullable<int> LiveRank_LeftValue { get; set; }
        public Nullable<decimal> LiveRank_Percentage { get; set; }
        public Nullable<bool> IsMaintainedFlag { get; set; }
    }

    
}