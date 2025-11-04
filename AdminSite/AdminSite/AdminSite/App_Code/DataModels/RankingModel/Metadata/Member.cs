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

    [MetadataType(typeof(Metadata.MetaMember))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberResource), Name = "Member")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class Member
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Code);
        }
    }

    namespace Metadata
    {
        public partial class MetaMember
        {
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.MemberResource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 1500, ResourceType = typeof(Resources.MemberResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.MemberResource), Name = "FullName")]
            [HideColumnIn(PageTemplate.Edit)]
            public string MemberNM { get; set; }

            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "RegisterDT")]
            [HideColumnIn(PageTemplate.Edit)]
            public System.DateTime RegisterDT { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.MemberResource), Name = "Site")]
            [HideColumnIn(PageTemplate.Edit)]
            public string SiteName { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.MemberResource), Name = "Currency")]
            [HideColumnIn(PageTemplate.Edit)]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
            public virtual pRank pRank { get; set; }
            public Nullable<int> RankID { get; set; }

            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 6500, ResourceType = typeof(Resources.RankingResource), Name = "RankFirstDT")]
            [HideColumnIn(PageTemplate.Edit)]
            public Nullable<System.DateTime> RankFirstDT { get; set; }

            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "RankUpDT")]
            [HideColumnIn(PageTemplate.Edit)]
            public Nullable<System.DateTime> RankUpDT { get; set; }

            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 8000, ResourceType = typeof(Resources.RankingResource), Name = "RankDownDT")]
            [HideColumnIn(PageTemplate.Edit)]
            public Nullable<System.DateTime> RankDownDT { get; set; }
            
            [Display(Order = 9000, ResourceType = typeof(Resources.MemberResource), Name = "Active")]
            public Nullable<bool> ActiveFG { get; set; }

            //[ScaffoldColumn(false)]
            public virtual MemberRanking MemberRanking { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<RainingRecord> RainingRecords { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<RoyaltyPayoutRecord> RoyaltyPayoutRecords { get; set; }
            //[ScaffoldColumn(false)]
            public virtual RoyaltyWallet RoyaltyWallet { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<WishListRecord> WishListRecords { get; set; }
        }
    }
}
