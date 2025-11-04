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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "GameResult")]
    [MetadataType(typeof(Metadata.MetaAGGameResult))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class GameResult { }

    namespace Metadata
    {
        public abstract class MetaAGGameResult
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "ResultID")]
            public long ResultID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "GmCode")]
            public string GmCode { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "TableCode")]
            public string TableCode { get; set; }

            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(-04:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "BeginTime")]
            public Nullable<System.DateTime> BeginTime { get; set; }

            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd hh:mm:sstt(-04:00)}")]
            [UIHint("Date", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "CloseTime")]
            public Nullable<System.DateTime> CloseTime { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "Dealer")]
            public string Dealer { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "ShoeCode")]
            public string ShoeCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.AGResource), Name = "Flag")]
            public Nullable<int> Flag { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.AGResource), Name = "BankerPoint")]
            public Nullable<int> BankerPoint { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.AGResource), Name = "PlayerPoint")]
            public Nullable<int> PlayerPoint { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.AGResource), Name = "CardNum")]
            public Nullable<int> CardNum { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.AGResource), Name = "Pair")]
            public Nullable<int> Pair { get; set; }
            
            [Display(Order = 13000, ResourceType = typeof(Resources.AGResource), Name = "GameType")]
            public string GameType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.AGResource), Name = "DragonPoint")]
            public Nullable<int> DragonPoint { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.AGResource), Name = "TigerPoint")]
            public Nullable<int> TigerPoint { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.AGResource), Name = "CardList")]
            public string CardList { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.AGResource), Name = "VID")]
            public string VID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.AGResource), Name = "PlattformType")]
            public string PlattformType { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.AGResource), Name = "FileID")]
            public long FileID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.AGResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 21000, ResourceType = typeof(Resources.AGResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 22000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 23000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 24000, ResourceType = typeof(Resources.AGResource), Name = "Version")]
            public int Version { get; set; }

            [Display(Order = 25000, ResourceType = typeof(Resources.AGResource), Name = "BetFile")]
            public virtual BetFile BetFile { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 26000, ResourceType = typeof(Resources.AGResource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }
        }
    }
}