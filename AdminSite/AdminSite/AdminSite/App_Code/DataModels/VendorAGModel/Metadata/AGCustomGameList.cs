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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "AGCustomGameList")]
    [MetadataType(typeof(Metadata.MetaAGCustomGameList))]
    [AllowDelete(true)]
    [AllowUpdate(true)]
    [AllowInsert(true)]
    public partial class AGCustomGameList { }

    namespace Metadata
    {
        public abstract class MetaAGCustomGameList
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "GameListID")]
            public long GameListID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "CustomGameTypeID")]
            public long CustomGameTypeID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "Sequence")]
            public Nullable<int> Sequence { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "CustomGameType")]
            public virtual AGCustomGameType CustomGameType { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "GameList")]
            public virtual AGGameList GameList { get; set; }
        }
    }
}