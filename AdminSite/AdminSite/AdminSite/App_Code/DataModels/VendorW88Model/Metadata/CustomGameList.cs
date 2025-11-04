namespace DataModels.VendorW88Model
{
    using DynamicData;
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
    using System.Linq;

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "CustomGameList")]
    [MetadataType(typeof(Metadata.Meta88CustomGameList))]
    [AllowDelete(true)]
    [AllowUpdate(true)]
    [AllowInsert(true)]
    public partial class CustomGameList { }

    namespace Metadata
    {
        public abstract class Meta88CustomGameList
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "GameListID")]
            public long GameListID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "CustomGameTypeID")]
            public long CustomGameTypeID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "Sequence")]
            public Nullable<int> Sequence { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "CustomGameType")]
            public virtual CustomGameType CustomGameType { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "GameList")]
            public virtual GameList GameList { get; set; }            
        }
    }
}