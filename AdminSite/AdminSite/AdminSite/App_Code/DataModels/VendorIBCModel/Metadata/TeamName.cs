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

    [MetadataType(typeof(Metadata.MetaTeamName))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "TeamName")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class TeamName : ICultureNamable
    {
        public override string ToString()
        {
            return String.Format("{0}", this.GetCultureName());
        }
    }

    namespace Metadata
    {
        public partial class MetaTeamName
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "VersionKey")]
            public Nullable<long> VersionKey { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetDetail> BetHistoryBetDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetDetail> BetHistoryBetDetails1 { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetVirtualSportDetail> BetHistoryBetVirtualSportDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetVirtualSportDetail> BetHistoryBetVirtualSportDetails1 { get; set; }
        }
    }
}
