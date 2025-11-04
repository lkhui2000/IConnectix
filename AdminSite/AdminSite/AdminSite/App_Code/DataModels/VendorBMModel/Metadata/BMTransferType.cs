namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "TransferTypeList")]
    [MetadataType(typeof(Metadata.MetadataBMTransferType))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMTransferType
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBMTransferType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "Type")]
            public int Type { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMResource), Name = "Description")]
            public string Description { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 3000, ResourceType = typeof(Resources.BMResource), Name = "Transfer")]
            public virtual ICollection<BMTransfer> Transfers { get; set; }
        }
    }
}