namespace DataModels.VendorIBCModel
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

    [MetadataType(typeof(Metadata.MetaLanguage))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "Language")]
    public partial class Language : ICultureNamable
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

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "IBCCode")]
            public string ShortCode { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }
        }
    }
}
