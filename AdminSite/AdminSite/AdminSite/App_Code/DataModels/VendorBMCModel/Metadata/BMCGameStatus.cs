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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "GameStatusList")]
    [MetadataType(typeof(Metadata.MetaBMCGameStatu))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCGameStatu
    {
    }

    namespace Metadata
    {
        public abstract class MetaBMCGameStatu
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "GameStatus")]
            public int gamestatus { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "GameMatchDetail")]
            public virtual ICollection<BMCCasino_GameMatchDetail> Casino_GameMatchDetail { get; set; }
        }
    }
}