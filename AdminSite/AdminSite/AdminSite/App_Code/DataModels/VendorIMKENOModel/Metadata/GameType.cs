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

    [MetadataType(typeof(Metadata.MetaGameType))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IMKENOResource), Name = "GameType")]
    public partial class IMKENOGameType
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Description);
        }
    }

    namespace Metadata
    {
        public partial class MetaGameType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOMarketCode> MarketCodes { get; set; }
        }
    }
}
