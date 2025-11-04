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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "GameType")]
    [MetadataType(typeof(Metadata.MetaBMCGameType))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCGameType
    {
    }

    namespace Metadata
    {
        public abstract class MetaBMCGameType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "GameID")]
            public int gameid { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "Description")]
            public string Description { get; set; }
        }
    }
}