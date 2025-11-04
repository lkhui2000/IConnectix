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

    [LocalizeDisplayName(ResourceType = typeof(Resources.RankingResource), Name = "pVendorProduct")]
    [MetadataType(typeof(Metadata.MetapVendorProduct))]
    public partial class pVendorProduct
    {
        public override string ToString()
        {
            return String.Format("{0} - {1}", this.VendorCode, this.ProductCode);
        }
    }

    namespace Metadata
    {
        public partial class MetapVendorProduct
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.RankingResource), Name = "Code")]
            public virtual pVendor pVendor { get; set; }
            public string VendorCode { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.RankingResource), Name = "ProductCode")]
            public string ProductCode { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<pRebate> pRebates { get; set; }
        }
    }
}