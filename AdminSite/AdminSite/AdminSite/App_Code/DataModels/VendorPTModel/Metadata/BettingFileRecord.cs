namespace DataModels.VendorPTModel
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

    [MetadataType(typeof(Metadata.MetaBettingFileRecord))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class BettingFileRecord
    {

    }


    namespace Metadata
    {

        public abstract class MetaBettingFileRecord {

            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "KeryxID")]
            public int KeryxID { get; set; }

            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "BettingDataFileID")]
            public int BettingDataFileID { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "BettingDataFileName")]
            public string BettingDataFileName { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.PTResource), Name = "GameDate")]
            public string GameDate { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.PTResource), Name = "GameType")]
            public string GameType { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "MemberCode")]
            public string MemberCode { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.PTResource), Name = "MemberName")]
            public string MemberName { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.PTResource), Name = "PlayerGroup")]
            public Nullable<int> PlayerGroup { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.PTResource), Name = "Country")]
            public string Country { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.PTResource), Name = "NoOfGames")]
            public Nullable<int> NoOfGames { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.PTResource), Name = "TotalBets")]
            public Nullable<decimal> TotalBets { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.PTResource), Name = "RealMoneyBets")]
            public Nullable<decimal> RealMoneyBets { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.PTResource), Name = "RealMoneyWins")]
            public Nullable<decimal> RealMoneyWins { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.PTResource), Name = "RealMoneyPayout")]
            public Nullable<decimal> RealMoneyPayout { get; set; }

            [Display(Order = 15000, ResourceType = typeof(Resources.PTResource), Name = "TotalWins")]
            public Nullable<decimal> TotalWins { get; set; }

            [Display(Order = 16000, ResourceType = typeof(Resources.PTResource), Name = "GameIncomeShare")]
            public Nullable<decimal> GameIncomeShare { get; set; }

            [Display(Order = 17000, ResourceType = typeof(Resources.PTResource), Name = "GamePayoutPercent")]
            public Nullable<decimal> GamePayoutPercent { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.PTResource), Name = "ProgressiveShare")]
            public Nullable<decimal> ProgressiveShare { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.PTResource), Name = "ProgressiveWins")]
            public Nullable<decimal> ProgressiveWins { get; set; }

            [Display(Order = 20000, ResourceType = typeof(Resources.PTResource), Name = "TotalLiveGameTips")]
            public Nullable<int> TotalLiveGameTips { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.PTResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string CreatedBy { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [ScaffoldColumn(false)]
            public string UpdatedBy { get; set; }

            [ScaffoldColumn(false)]
            public byte[] Version { get; set; }

            [ScaffoldColumn(false)]
            public virtual BettingDataFile BettingDataFile { get; set; }

        }
        
    }
}