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

    [MetadataType(typeof(Metadata.MetaTransfer))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "Transfer")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class IMSPORTTransfer
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public partial class MetaTransfer
        {
            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "RefID")]
            public long RefID { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual IMSPORTMember Member { get; set; }
            public string VendorMemberID { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "APICall")]
            public virtual IMSPORTAPICall APICall { get; set; }
            public Nullable<long> CallID { get; set; }

            [FilterUIHint("NumberRange")]
            [CurrencyFormat]
            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "Amount")]
            public decimal Amount { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "TransferDirection")]
            public virtual IMSPORTTransferDirection TransferDirection { get; set; }
            public string DirectionCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 7000, ResourceType = typeof(Resources.IMKENOResource), Name = "TransactionID")]
            public string TransactionID { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 8000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }
        }
    }
}
