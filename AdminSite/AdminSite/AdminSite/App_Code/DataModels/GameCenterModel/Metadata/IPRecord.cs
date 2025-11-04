namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IPRecordResource), Name = "IPRecord")]
    [MetadataType(typeof(MetaIPRecord))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowUpdate(false)]

    public partial class IPRecord
    {
        public override string ToString()
        {
            return string.Format("{0:00000}", this.ID);
        }
    }

    namespace Metadata
    {

        [DisplayColumn("Address", "ID", true)]
        public abstract class MetaIPRecord
        {
            [ScaffoldColumn(true)]
            [DisplayFormat(DataFormatString="{0:00000}")]
            [Display(Order = 100000, ResourceType = typeof(Resources.IPRecordResource), Name = "ID")]
            public long ID { get; set; }



            [FilterUIHint("ForeignKeyText", null
                , FilterHintParams.ForeignKeyTextPropertyName, "Code")]
            [Display(Order = 200000, ResourceType = typeof(Resources.IPRecordResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }




            [FilterUIHint("ForeignKeyMultipleWhere", null
                , FilterHintParams.ForeignKeyMultipleWherePropertyName, "Address")]
            [Display(Order = 300000, ResourceType = typeof(Resources.IPRecordResource), Name = "IP")]
            public virtual IP IP { get; set; }
            public string IPAddress { get; set; }




            [Display(Order = 400000, ResourceType = typeof(Resources.IPRecordResource), Name = "IPAction")]
            public virtual IPAction IPAction { get; set; }
            public string IPActionCode { get; set; }




            [ScaffoldColumn(false)]
            public virtual IPRecordSummary IPRecordSummary { get; set; }


            [ScaffoldColumn(false)]
            public virtual IPMemberAccess IPMemberAccess { get; set; }




            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 500000, ResourceType = typeof(Resources.IPRecordResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }



            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 600000, ResourceType = typeof(Resources.IPRecordResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }



            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 700000, ResourceType = typeof(Resources.IPRecordResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }



            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 800000, ResourceType = typeof(Resources.IPRecordResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            
            
            
            
        }
    }
}