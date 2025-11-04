namespace DataModels.VendorIMKENOModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.DataAnnotations;
    using System.Linq;
    using DynamicData;

    [MetadataType(typeof(Metadata.MetaMarketCode))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IMKENOResource), Name = "MarketCode")]
    public partial class IMKENOMarketCode
    {
        public override string ToString()
        {
            return String.Format("{0}-{1}", this.GameType, this.Market);
        }
    }

    namespace Metadata
    {
        public partial class MetaMarketCode
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IMKENOResource), Name = "GameType")]
            public virtual IMKENOGameType GameType1 { get; set; }
            public string GameType { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IMKENOResource), Name = "Market")]
            public string Market { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOBetHistory> BetHistories { get; set; }
        }
    }
}
