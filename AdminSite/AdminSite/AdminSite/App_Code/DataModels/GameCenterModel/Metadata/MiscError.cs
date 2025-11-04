namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(MetaMiscLog))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.MiscLogResource), Name = "MiscLog")]
    [AllowInsert(false)]
    [AllowDelete(false)]
    public partial class MiscLog : IAuditable
    {
        public override string ToString()
        {
            return string.Format("{0:000000}", this.ID);
        }
    }



    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaMiscLog
        {
            [FilterUIHint("Where")]
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString="{0:000000}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.MiscLogResource), Name = "ID")]
            public long ID { get; set; }




            [FilterUIHint("Contains")]
            [Editable(false)]
            [UIHint("Text", null
                , UIHintParams.TextFull, true
                )]
            [Display(Order = 3000, ResourceType = typeof(Resources.MiscLogResource), Name = "Message")]
            public string Message { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [UIHint("Text", null
                , UIHintParams.TextFull, true
                , UIHintParams.TextPre, true
                )]
            [Editable(false)]
            [Display(Order = 4000, ResourceType = typeof(Resources.MiscLogResource), Name = "Detail")]
            public string Detail { get; set; }




            [FilterUIHint("Contains")]
            [UIHint("Text", null
                , UIHintParams.TextFull, true)]
            [Editable(false)]
            [Display(Order = 5000, ResourceType = typeof(Resources.MiscLogResource), Name = "Source")]
            public string Source { get; set; }




            [FilterUIHint("Contains")]
            [Editable(false)]
            [Display(Order = 6000, ResourceType = typeof(Resources.MiscLogResource), Name = "RefTableName")]
            public string RefTableName { get; set; }



            [FilterUIHint("Contains")]
            [Editable(false)]
            [Display(Order = 7000, ResourceType = typeof(Resources.MiscLogResource), Name = "RefID")]
            public string RefID { get; set; }



            [FilterUIHint("Contains")]
            [Editable(false)]
            [Display(Order = 8000, ResourceType = typeof(Resources.MiscLogResource), Name = "LogLevel")]
            public string LogLevel { get; set; }



            [FilterUIHint("Contains")]
            [UIHint("Text", null
                , UIHintParams.TextFull, true
                )]
            [Editable(false)]
            [Display(Order = 9000, ResourceType = typeof(Resources.MiscLogResource), Name = "Application")]
            public string Application { get; set; }


            
            [Display(Order = 10000, ResourceType = typeof(Resources.MiscLogResource), Name = "Resolved")]
            public Nullable<bool> Resolved { get; set; }



            [FilterUIHint("Contains")]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.MiscLogResource), Name = "Remark")]
            public string Remark { get; set; }




            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From3MonthAgo
                            //, FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeMonthRange, 6
                , FilterHintParams.DateRangeReferEnvironmentTimezone, true
                , FilterHintParams.DateRangeIncludeTime, true
                )]
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 12000, ResourceType = typeof(Resources.MiscLogResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 13000, ResourceType = typeof(Resources.MiscLogResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }



            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 14000, ResourceType = typeof(Resources.MiscLogResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }



            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 15000, ResourceType = typeof(Resources.MiscLogResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }
        }
    }
}