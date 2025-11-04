namespace DataModels.VendorBM1Model
{
    using DynamicData.WebControls;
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

    [MetadataType(typeof(Metadata.MetadataBM1Currency))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "CurrencyList")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1Currency
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBM1Currency
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "MapCode")]
            public string MapCode { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BM1Resource), Name = "Members")]
            public virtual ICollection<BM1Member> Members { get; set; }
        }
    }
}