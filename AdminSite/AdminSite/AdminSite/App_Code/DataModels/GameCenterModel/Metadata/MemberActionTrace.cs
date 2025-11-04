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



    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberActionTraceResource), Name = "MemberActionTrace")]
    [MetadataType(typeof(MetaMemberActionTrace))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    public partial class MemberActionTrace
    {

    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaMemberActionTrace
        {
            [FilterUIHint("Where")]
            [DisplayFormat(DataFormatString="{0:0000000}")]
            [Display(Order = 1000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "ID", AutoGenerateField=true)]
            public long ID { get; set; }



            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Code")]
            [Display(Order = 2000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }



            [FilterUIHint("Contains")]
            [UIHint("Text", null, UIHintParams.TextFull, true)]
            [Display(Order = 3000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "Actions")]
            public string Actions { get; set; }



            [FilterUIHint("Contains")]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 4000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "Remarks")]
            [UIHint("Text", null, UIHintParams.TextFull, true)]
            public string Remarks { get; set; }




            [ScaffoldColumn(false)]
            [Display(Order = 5000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "Changes")]
            public string Changes { get; set; }


            [HideColumnIn(PageTemplate.List)]
            [DataType(DataType.Url)]
            [Display(Order = 6000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "URL")]
            public string URL { get; set; }


            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Address")]
            [Display(Order = 7000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "IP")]
            public virtual IP IP { get; set; }
            public string IPAddress { get; set; }


            [Display(Order = 8000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "Duration")]
            public Nullable<int> Duration { get; set; }


            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From1MonthAgo
                , FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeDayRange, 60
                )]
            [Display(Order = 9000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            [Display(Order = 10000000, ResourceType = typeof(Resources.MemberActionTraceResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }


            


            
        }
    }
}