namespace DataModels.VendorBM1Model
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

    [MetadataType(typeof(Metadata.MetadataBM1BetResult))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "BetResult")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1BetResult
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBM1BetResult
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "Result")]
            public int result { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "Result")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "BetHistory")]
            public virtual ICollection<BM1BetHistory_Lottery> BetHistory_Lottery { get; set; }
        }
    }
}