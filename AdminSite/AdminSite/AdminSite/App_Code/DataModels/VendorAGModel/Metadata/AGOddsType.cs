namespace DataModels.VendorAGModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "AGOddsType")]
    [MetadataType(typeof(Metadata.MetaAGOddsType))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class AGOddsType { }

    namespace Metadata
    {
        public abstract class MetaAGOddsType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "OddsTypeID")]
            public long OddsTypeID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "OddsTypeCode")]
            public string OddsTypeCode { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "Define")]
            public string Define { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "Members")]
            public virtual ICollection<Member> Members { get; set; }
        }
    }
}