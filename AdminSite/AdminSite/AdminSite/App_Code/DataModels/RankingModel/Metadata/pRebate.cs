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

    [MetadataType(typeof(Metadata.MetapRebate))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "pRebate")]
    public partial class pRebate : IAuditable
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public partial class MetapRebate
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
            public virtual pRank pRank { get; set; }
            public int RankID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "Code")]
            public virtual pVendorProduct pVendorProduct { get; set; }
            public string VendorCode { get; set; }
            public string ProductCode { get; set; }

            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "RebatePerc")]
            public Nullable<decimal> RebatePercentage { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "Turnover_Min")]
            public Nullable<decimal> Turnover_Min { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "Turnover_Max")]
            public Nullable<decimal> Turnover_Max { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.RankingResource), Name = "Max_7Day_Payout")]
            public Nullable<decimal> Max_7Day_Payout { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 9000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 10000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 11000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 12000, ResourceType = typeof(Resources.RankingResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }
        }
    }
}
