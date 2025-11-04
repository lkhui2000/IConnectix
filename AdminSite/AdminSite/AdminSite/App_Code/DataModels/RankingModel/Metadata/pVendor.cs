namespace DataModels.RankingModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;

    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "pVendor")]
    [MetadataType(typeof(Metadata.MetapVendor))]
    public partial class pVendor
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Code);
        }
    }

    namespace Metadata
    {
        public partial class MetapVendor
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "Remark")]
            public string Remarks { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.RankingResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<pVendorProduct> pVendorProducts { get; set; }
        }
    }
}