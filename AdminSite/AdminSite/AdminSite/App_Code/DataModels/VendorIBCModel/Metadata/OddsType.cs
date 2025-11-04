namespace DataModels.VendorIBCModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System.Linq;
    using DynamicData;

    [MetadataType(typeof(Metadata.MetaOddsType))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "OddsType")]
    public partial class OddsType
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Define);
        }
    }

    namespace Metadata
    {
        public partial class MetaOddsType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int OddsTypeID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Define { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }
        }
    }
}
