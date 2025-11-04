namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "BetResultList")]
    [MetadataType(typeof(Metadata.MetadataBMBetResult))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMBetResult
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBMBetResult
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "Result")]
            public int result { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMResource), Name = "Description")]
            public string Description { get; set; }

             [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 3000, ResourceType = typeof(Resources.BMResource), Name = "BetHistory")]
            public virtual ICollection<BMBetHistory_Lottery> BetHistory_Lottery { get; set; }
        }
    }
}