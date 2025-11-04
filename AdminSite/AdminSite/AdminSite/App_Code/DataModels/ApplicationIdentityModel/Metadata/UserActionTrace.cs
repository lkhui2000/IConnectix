namespace DataModels.ApplicationIdentityModel
{
    using DataModels.ApplicationIdentityModel.Metadata;
    using DynamicData.WebControls;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;


    [LocalizeDisplayName(ResourceType = typeof(Resources.UserActionTraceResource), Name = "UserActionTrace")]
    [MetadataType(typeof(MetaUserActionTrace))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class UserActionTrace
    {
    }

    namespace Metadata
    {

        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaUserActionTrace
        {

            [FilterUIHint("Where")]
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString="{0:000000}")]
            [Display(Order = 1000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "ID", AutoGenerateField=true)]
            public long ID { get; set; }



            [Display(Order = 2000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "AspNetUser")]
            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "UserName")]
            public virtual AspNetUser AspNetUser { get; set; }
            public string UserId { get; set; }



            [UIHint("Text", null
                , UIHintParams.TextFull, true)]
            [FilterUIHint("Contains")]
            [Display(Order = 3000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "Remarks")]
            public string Remarks { get; set; }


            [UIHint("URL")]
            [Display(Order = 4000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "URL")]
            public string URL { get; set; }

            [FilterUIHint("Where")]
            [UIHint("ReferRecord", null
                , UIHintParams.ReferRecordModelName, "GameCenter"
                , UIHintParams.ReferRecordTableName, "IPs"
                , UIHintParams.ReferRecordColumnName, "Address"
                , UIHintParams.ReferRecordPageAction, "Details"
                )]
            [Display(Order = 5000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "IP")]
            public string IP { get; set; }


                  
            [FilterUIHint("DateRange", null
                , FilterHintParams.DateRangePreset, DateRangeOption.From6WeekAgo
                , FilterHintParams.DateRangeRequired, true
                , FilterHintParams.DateRangeDayRange, 65
                )]
            [Display(Order = 6000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }



            [ScaffoldColumn(false)]
            [Display(Order = 7000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }




            [ScaffoldColumn(false)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "ModelName")]
            public string ModelName { get; set; }



            [ScaffoldColumn(false)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "TableName")]
            public string TableName { get; set; }



            [ScaffoldColumn(false)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "Action")]
            public string Action { get; set; }



            [ScaffoldColumn(false)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.UserActionTraceResource), Name = "Keys")]
            public string Keys { get; set; }


            
        }
    }
}