namespace DataModels.OfflinePaymentGatewayModel
{
    using DataModels.OfflinePaymentGatewayModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;


    [MetadataType(typeof(MetaTransferImage))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class TransferImage
    { 
    }


    namespace Metadata
    {
        public abstract class MetaTransferImage
        {
            
            public long ID { get; set; }
            


            [ScaffoldColumn(true)]
            [UIHint("Image")]
            [Display(Order = 10000000, ResourceType = typeof(Resources.OPGTransferImageResource), Name = "TransferImage")]
            public byte[] TransferImage1 { get; set; }



            
            public virtual Transfer Transfer { get; set; }
            public Nullable<long> TransferID { get; set; }
        }
    }

}