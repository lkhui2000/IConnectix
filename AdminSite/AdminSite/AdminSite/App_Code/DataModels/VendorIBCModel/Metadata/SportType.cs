namespace DataModels.VendorIBCModel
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

    [MetadataType(typeof(Metadata.MetaSportType))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "SportType")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class SportType
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Type);
        }
    }

    namespace Metadata
    {
        public partial class MetaSportType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Name")]
            public string Type { get; set; }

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
