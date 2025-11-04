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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "APIUrlCallType")]
    [MetadataType(typeof(Metadata.MetaAPIUrlCallType))]
    public partial class IMSPORTAPIUrlCallType
    {
        public override string ToString()
        {
            return String.Format("{0}", this.CallType);
        }
    }

    namespace Metadata
    {
        public abstract class MetaAPIUrlCallType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "CallType")]
            public string CallType { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTAPIUrl> APIUrls { get; set; }
        }
    }
}