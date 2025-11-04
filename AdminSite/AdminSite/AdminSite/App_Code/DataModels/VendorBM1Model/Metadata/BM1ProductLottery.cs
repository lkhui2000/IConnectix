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

    [MetadataType(typeof(Metadata.MetaBM1ProductLottery))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "ProductLottery")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1ProductLottery
    {
    }

    namespace Metadata
    {
        public abstract class MetaBM1ProductLottery
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "sysid")]
            public int sysid { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "Active")]
            public Nullable<bool> Active { get; set; }
        }
    }
}