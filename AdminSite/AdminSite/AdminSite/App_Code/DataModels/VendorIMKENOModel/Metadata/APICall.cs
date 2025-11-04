namespace DataModels.VendorIMKENOModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "APICall")]
    [MetadataType(typeof(Metadata.MetaAPICall))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class IMKENOAPICall
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaAPICall
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IMKENOResource), Name = "SerialNo")]
            [FilterUIHint("Contains")]
            public string SerialNo { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "MethodCalled")]
            public virtual IMKENOAPIMethod APIMethod { get; set; }
            public string MethodCalled { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual IMKENOMember Member { get; set; }
            public string VendorMemberID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "MessageSent")]
            public string MessageSent { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "MessageReceived")]
            public string MessageReceived { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.IMKENOResource), Name = "ResponseCode")]
            public virtual IMKENOResponseCode ResponseCode { get; set; }
            public Nullable<int> Code { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.IMKENOResource), Name = "CodeMsg")]
            public string Msg { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 9000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOCheckBalance> CheckBalances { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOTransfer> Transfers { get; set; }
        }
    }
}