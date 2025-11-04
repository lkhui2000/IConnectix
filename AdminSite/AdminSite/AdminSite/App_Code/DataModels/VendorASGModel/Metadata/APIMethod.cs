namespace DataModels.VendorASGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.ASGResource), Name = "APIMethod")]
    [MetadataType(typeof(Metadata.MetaAPIMethod))]
    public partial class APIMethod
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Method);
        }
    }

    namespace Metadata
    {
        public abstract class MetaAPIMethod
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.ASGResource), Name = "Method")]
            public string Method { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<APICall> APICalls { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<APIUrl> APIUrls { get; set; }
        }
    }
}