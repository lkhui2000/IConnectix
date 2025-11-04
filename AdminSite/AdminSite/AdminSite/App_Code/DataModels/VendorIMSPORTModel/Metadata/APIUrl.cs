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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "APIUrl")]
    [MetadataType(typeof(Metadata.MetaAPIUrl))]
    public partial class IMSPORTAPIUrl
    {
        public override string ToString()
        {
            return String.Format("{0}-{1}-{2}", this.CallType, this.SiteDomain, this.AccountName);
        }
    }

    namespace Metadata
    {
        public abstract class MetaAPIUrl
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "CallType")]
            public virtual IMSPORTAPIUrlCallType APIUrlCallType { get; set; }
            public string CallType { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "SiteDomain")]
            public string SiteDomain { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public virtual IMSPORTAccount Account { get; set; }
            public string AccountName { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.IMKENOResource), Name = "Site")]
            public virtual IMSPORTSite Site { get; set; }
            public string Url { get; set; }
        }
    }
}