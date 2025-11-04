namespace DataModels.VendorBMCModel
{
    using DynamicData.WebControls;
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "BetResult")]
    [MetadataType(typeof(Metadata.MetaBMCBetResult))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCBetResult
    {
    }

    namespace Metadata
    {
        public abstract class MetaBMCBetResult
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "Result")]
            public int result { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "BetHistory")]
            public virtual ICollection<BMCCasino_BetHistory> Casino_BetHistory { get; set; }
        }
    }
}