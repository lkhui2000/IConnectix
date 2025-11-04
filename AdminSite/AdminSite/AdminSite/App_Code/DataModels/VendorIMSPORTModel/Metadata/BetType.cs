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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "BetType")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    [MetadataType(typeof(Metadata.MetaBetType))]
    public partial class IMSPORTBetType
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Label);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBetType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "BetType")]
            public string Label { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTBetHistory> BetHistories { get; set; }
        }
    }
}