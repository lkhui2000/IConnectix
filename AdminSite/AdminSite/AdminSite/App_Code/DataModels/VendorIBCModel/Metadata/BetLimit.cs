namespace DataModels.VendorIBCModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "MaxBetLimitSetting")]
    [MetadataType(typeof(Metadata.MetaBetLimit))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class BetLimit
    {
        public override string ToString()
        {
            return String.Format("{0}-{1}", this.Currency, SportType);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBetLimit
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public virtual Account Account { get; set; }
            public string AccountName { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public int CurrencyID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "SportType")]
            public string SportType { get; set; }

            [CurrencyFormat]
            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "MinBet")]
            public Nullable<decimal> MinBet { get; set; }

            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "MaxBet")]
            public Nullable<decimal> MaxBet { get; set; }

            [CurrencyFormat]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "MaxBetPerMatch")]
            public Nullable<decimal> MaxBetPerMatch { get; set; }

            [CurrencyFormat]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "MaxBetPerBall")]
            public Nullable<decimal> MaxBetPerBall { get; set; }

        }
    }
}