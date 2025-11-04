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

    [MetadataType(typeof(Metadata.MetaRoyaltyPayoutRecord))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "ShareholderPayoutDetail")]
    [AllowDelete(false)]
    [AllowInsert(false)]
    public partial class RoyaltyPayoutRecord : IAuditable
    {
        public override string ToString()
        {
            return String.Format("{0:0000000}", this.ID);
        }
    }

    namespace Metadata
    {
        public partial class MetaRoyaltyPayoutRecord
        {
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString = "{0:0000000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Where")]
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "ShareholderPayoutGroup")]
            public virtual RoyaltyPayoutGroup RoyaltyPayoutGroup { get; set; }
            public int PayoutGroupID { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "Amount")]
            public decimal Amount { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "Approved")]
            public Nullable<bool> IsApprovedFG { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }
            
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 8000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 9000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 10000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }
        }
    }
}
