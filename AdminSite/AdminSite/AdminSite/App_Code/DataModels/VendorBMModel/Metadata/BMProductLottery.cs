namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "ProductLottery")]
    [MetadataType(typeof(Metadata.MetadataBMProductLottery))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMProductLottery
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBMProductLottery
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "sysid")]
            public int sysid { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMResource), Name = "Sys_Name")]
            public string Description { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 3000, ResourceType = typeof(Resources.BMResource), Name = "BetLotteryResult")]
            public virtual ICollection<BMBetLotteryResult> BetLotteryResults { get; set; }
        }
    }
}