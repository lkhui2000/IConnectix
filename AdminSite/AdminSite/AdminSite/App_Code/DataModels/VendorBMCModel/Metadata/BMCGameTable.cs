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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "GameTable")]
    [MetadataType(typeof(Metadata.MetaBMCGameTable))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCGameTable
    {
    }

    namespace Metadata
    {
        public abstract class MetaBMCGameTable
        {
            [ScaffoldColumn(true)]
            [FilterUIHint("Contains")]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "TableID")]
            public int tableid { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "tableNo")]
            public string tableno { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "tablenm")]
            public string tablename { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "GameName")]
            public string gamename { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "BetHistory")]
            public virtual ICollection<BMCCasino_BetHistory> Casino_BetHistory { get; set; }
        }
    }
}