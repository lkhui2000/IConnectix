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

    [MetadataType(typeof(Metadata.MetaBM1TransferType))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "TransferType")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1TransferType
    {
    }

    namespace Metadata
    {
        public abstract class MetaBM1TransferType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "Type")]
            public int Type { get; set; }

            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "Transfer")]
            public virtual ICollection<BM1Transfer> Transfers { get; set; }
        }
    }
}