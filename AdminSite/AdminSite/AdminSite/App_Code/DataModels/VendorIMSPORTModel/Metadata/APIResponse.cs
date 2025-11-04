namespace DataModels.VendorIMSPORTModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IMKENOResource), Name = "APIResponse")]
    [MetadataType(typeof(Metadata.MetaAPIResponse))]
    public partial class IMSPORTAPIResponse
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaAPIResponse
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "MessageReceived")]
            public string MessageReceived { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public System.DateTime CreatedDate { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "VendorMemberID")]
            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public virtual IMSPORTMember Member { get; set; }
            public string VendorMemberID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "MessageSent")]
            public string MessageSent { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.IMKENOResource), Name = "ResponseCode")]
            public virtual IMSPORTResponseCode ResponseCode { get; set; }
            public Nullable<int> Code { get; set; }

            [FilterUIHint("DateRange")]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }
        }
    }
}