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

    [MetadataType(typeof(Metadata.MetaResponseCode))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IMKENOResource), Name = "ResponseCode")]
    public partial class IMSPORTResponseCode
    {
        public override string ToString()
        {
            return String.Format("{0}:{1}", this.Code, this.Msg);
        }
    }

    namespace Metadata
    {
        public partial class MetaResponseCode
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IMKENOResource), Name = "CodeMsg")]
            public string Msg { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTAPICall> APICalls { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTAPIResponse> APIResponses { get; set; }
        }
    }
}
