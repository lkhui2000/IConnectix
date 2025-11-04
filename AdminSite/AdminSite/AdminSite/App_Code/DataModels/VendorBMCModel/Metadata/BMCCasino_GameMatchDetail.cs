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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "GameMatchDetail")]
    [MetadataType(typeof(Metadata.MetaBMCCasino_GameMatchDetail))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCCasino_GameMatchDetail
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBMCCasino_GameMatchDetail
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "ID")]
            public int ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "GameItemNo")]
            public string gameItemNo { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "tablenm")]
            public string tablenm { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "tableNo")]
            public string tableNo { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "TableID")]
            public Nullable<int> tableId { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BMCResource), Name = "btime")]
            public Nullable<System.DateTime> btime { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.BMCResource), Name = "etime")]
            public Nullable<System.DateTime> etime { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BMCResource), Name = "GameStatus")]
            public virtual BMCGameStatu GameStatu { get; set; }
            public Nullable<int> status { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BMCResource), Name = "GameResult")]
            public string gameResult { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.BMCResource), Name = "GameData")]
            public string gameData { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            
        }
    }
}