namespace DataModels.VendorIBCModel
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
    public partial class APICall
    {
        public override string ToString()
        {
            return String.Format("{0}", this.CallID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("CallID", "CallID", true)]
        public abstract class MetaAPICall
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long CallID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "MethodCalled")]
            public string MethodCalled { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public string VendorMemberID { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "MessageSent")]
            public string MessageSent { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "MessageReceived")]
            public string MessageReceived { get; set; }

            [ScaffoldColumn(false)]
            public virtual ErrorCode ErrorCode { get; set; }
            public Nullable<int> ErrorCodeID { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }
        }
    }
}