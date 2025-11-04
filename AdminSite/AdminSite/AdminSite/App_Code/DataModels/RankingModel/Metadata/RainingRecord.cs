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

    [MetadataType(typeof(Metadata.MetaRainingRecord))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "RainingDaysDetail")]
    [AllowInsert(false)]
    [AllowDelete(false)]
    public partial class RainingRecord
    {
        public override string ToString()
        {
            return String.Format("{0:0000000}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]

        public partial class MetaRainingRecord
        {
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString = "{0:0000000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Ranking")]
            public virtual pRank pRank { get; set; }
            public int RankID { get; set; }

            [UIHint("Decimal", null, UIHintParams.DecimalInPercentage, true)]
            [Display(Order = 4000, ResourceType = typeof(Resources.RankingResource), Name = "LosePercent")]
            public decimal LosePerc { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.RankingResource), Name = "Amount")]
            public decimal Amount { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.RankingResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.RankingResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDT { get; set; }
        }
    }
}
