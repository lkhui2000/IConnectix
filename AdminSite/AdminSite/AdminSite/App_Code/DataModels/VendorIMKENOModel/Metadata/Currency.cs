namespace DataModels.VendorIMKENOModel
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
    public partial class IMKENOCurrency
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Code);
        }
    }

    namespace Metadata
    {
        public partial class MetaCurrency
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "CurrencyCode")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOBetHistory> BetHistories { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOMember> Members { get; set; }
        }
    }
}