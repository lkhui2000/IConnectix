namespace DataModels.VendorAGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "BetFile")]
    [MetadataType(typeof(Metadata.MetaAGBetFile))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BetFile { }
    
    namespace Metadata
    {
        public abstract class MetaAGBetFile
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "FileID")]
            public long FileID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "FileName")]
            public string FileName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "LastRowNo")]
            public int LastRowNo { get; set; }

            [FilterUIHint("DateRange", null, FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo, FilterHintParams.DateRangeRequired, true, FilterHintParams.DateRangeDayRange, 45)]
            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.AGResource), Name = "BetRecords")]
            public virtual ICollection<BetRecord> BetRecords { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.AGResource), Name = "EGamesBetRecords")]
            public virtual ICollection<EGamesBetRecord> EGamesBetRecords { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.AGResource), Name = "GameResults")]
            public virtual ICollection<GameResult> GameResults { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.AGResource), Name = "TransferRecords")]
            public virtual ICollection<TransferRecord> TransferRecords { get; set; }
        }
    }
}