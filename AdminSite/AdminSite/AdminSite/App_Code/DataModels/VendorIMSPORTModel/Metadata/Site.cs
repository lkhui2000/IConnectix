namespace DataModels.VendorIMSPORTModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.DataAnnotations;
    using System.Linq;
    using DynamicData;

    [MetadataType(typeof(Metadata.MetaSite))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IMKENOResource), Name = "Site")]
    public partial class IMSPORTSite
    {
        public override string ToString()
        {
            return String.Format("{0}", this.SiteName);
        }
    }

    namespace Metadata
    {
        public partial class MetaSite
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "SiteName")]
            public string SiteName { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Code")]
            public string ShortCode { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTAPIUrl> APIUrls { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTMember> Members { get; set; }
        }
    }
}
