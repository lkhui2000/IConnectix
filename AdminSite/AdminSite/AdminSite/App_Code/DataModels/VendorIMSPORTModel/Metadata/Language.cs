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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "Language")]
    [MetadataType(typeof(Metadata.MetaLanguage))]
    public partial class IMSPORTLanguage : ICultureNamable
    {
        public override string ToString()
        {
            return String.Format("{0}({1})", this.GetCultureName(), this.Code);
        }
    }

    namespace Metadata
    {
        public partial class MetaLanguage
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Code")]
            public string ShortCode { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }
        }
    }
}
