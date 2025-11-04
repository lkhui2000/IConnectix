namespace DataModels.VendorIBCModel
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

    [MetadataType(typeof(Metadata.MetaTransferStatus))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "TransferStatus")]
    public partial class TransferStatu
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Status);
        }
    }

    namespace Metadata
    {
        public partial class MetaTransferStatus
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int StatusID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Status")]
            public string Status { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Transfer> Transfers { get; set; }
        }
    }
}
