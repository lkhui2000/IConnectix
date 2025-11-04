namespace DataModels.VendorIMSPORTModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System.Linq;
    using DynamicData;

    [MetadataType(typeof(Metadata.MetaTransferDirection))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "TransferDirection")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class IMSPORTTransferDirection
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Description);
        }
    }

    namespace Metadata
    {
        public partial class MetaTransferDirection
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTTransfer> Transfers { get; set; }
        }
    }
}
