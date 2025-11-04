namespace DataModels.VendorBMCModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "TransferTypeList")]
    [MetadataType(typeof(Metadata.MetaBMCTransferType))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCTransferType
    {
    }

    namespace Metadata
    {
        public abstract class MetaBMCTransferType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "Type")]
            public int Type { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "Transfer")]
            public virtual ICollection<BMCTransfer> Transfers { get; set; }
        }
    }
}