namespace DataModels.VendorIBCModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "Currency")]
    [MetadataType(typeof(Metadata.MetaCurrency))]
    public partial class Currency
    {
        public override string ToString()
        {
            return String.Format("{0}", this.CurrencyCode);
        }
    }

    namespace Metadata
    {
        public partial class MetaCurrency
        {
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int CurrencyID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "CurrencyCode")]
            public string CurrencyCode { get; set; }

            [Display(Order = 30001, ResourceType = typeof(Resources.IBCResource), Name = "Name")]
            public string Name { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<CheckBalance> CheckBalances { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetCasinoDetail> BetHistoryBetCasinoDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetDetail> BetHistoryBetDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetHorseDetail> BetHistoryBetHorseDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetLiveCasinoDetail> BetHistoryBetLiveCasinoDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetNumberDetail> BetHistoryBetNumberDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetVirtualSportDetail> BetHistoryBetVirtualSportDetails { get; set; }
        }
    }
}