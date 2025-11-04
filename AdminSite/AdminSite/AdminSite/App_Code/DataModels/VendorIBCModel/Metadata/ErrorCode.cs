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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "ErrorCode")]
    [MetadataType(typeof(Metadata.MetaErrorCode))]
    public partial class ErrorCode
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ErrorCodeID);
        }
    }

    namespace Metadata
    {
        public partial class MetaErrorCode
        {
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int ErrorCodeID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Status")]
            public string Text { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<APICall> APICalls { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<CheckBalance> CheckBalances { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<Transfer> Transfers { get; set; }
        }
    }
}