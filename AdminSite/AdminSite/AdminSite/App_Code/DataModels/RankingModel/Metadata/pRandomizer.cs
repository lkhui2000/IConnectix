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

    [MetadataType(typeof(Metadata.MetapRandomizer))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "Randomizer")]
    public partial class pRandomizer : IAuditable
    {
        public override string ToString()
        {
            return String.Format("{0:0000000}", this.ID);
        }
    }

    namespace Metadata
    {
        public partial class MetapRandomizer
        {
            [ScaffoldColumn(false)]
            public int ID { get; set; }

            [CurrencyFormat]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "Amount")]
            public decimal NetProfitAmt { get; set; }

            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "MaxChangePercent")]
            public decimal MaxMinPerc { get; set; }

            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "MaxVariancePercent")]
            public decimal VariationPerc { get; set; }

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
