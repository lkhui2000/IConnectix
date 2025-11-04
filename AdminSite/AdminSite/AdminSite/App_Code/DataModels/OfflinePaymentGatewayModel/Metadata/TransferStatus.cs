namespace DataModels.OfflinePaymentGatewayModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using DataModels.OfflinePaymentGatewayModel.Metadata;

    [LocalizeDisplayName(ResourceType = typeof(Resources.OPGTransferStatusResource), Name = "TransferStatus")]
    [MetadataType(typeof(MetaTransferStatus))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowNavigation(false)]
    public partial class TransferStatus : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public abstract class MetaTransferStatus
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.OPGTransferStatusResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.OPGTransferStatusResource), Name = "Name")]
            public string Name { get; set; }


            [UIHint("Names")]
            [Display(Order = 5000, ResourceType = typeof(Resources.OPGTransferStatusResource), Name = "Names")]
            public string Names { get; set; }



            [ScaffoldColumn(false)]
            public string Description { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<Transfer> Transfers { get; set; }
        }
 
    }
}