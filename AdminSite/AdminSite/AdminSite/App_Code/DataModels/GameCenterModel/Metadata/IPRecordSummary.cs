namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(MetaIPRecordSummary))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IPRecordSummaryResource), Name = "IPRecordSummary")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class IPRecordSummary
    {
        //public override string ToString()
        //{
        //    return string.Format("", this.)
        //}
    }

    namespace Metadata
    {

        public abstract class MetaIPRecordSummary
        {

            [FilterUIHint("ForeignKeyText", null
                , FilterHintParams.ForeignKeyTextPropertyName, "Code")]
            [Display(Order = 100000, ResourceType = typeof(Resources.IPRecordSummaryResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }



            [FilterUIHint("ForeignKeyText", null
                , FilterHintParams.ForeignKeyTextPropertyName, "Address")]
            [Display(Order = 200000, ResourceType = typeof(Resources.IPRecordSummaryResource), Name = "IP")]
            public virtual IP IP { get; set; }
            public string IPAddress { get; set; }




            [Display(Order = 300000, ResourceType = typeof(Resources.IPRecordSummaryResource), Name = "IPAction")]
            public virtual IPAction IPAction { get; set; }
            public string IPActionCode { get; set; }


            [UIHint("ReferChildren", null
                , UIHintParams.ReferChildrenChildrenColumnName, "IPRecords"
                )]
            [FilterUIHint("NumberRange")]
            [Display(Order = 400000, ResourceType = typeof(Resources.IPRecordSummaryResource), Name = "RecordCount")]
            public Nullable<long> RecordCount { get; set; }



            //[UIHint("ReferChildren", null
            //    , UIHintParams.ReferChildrenChildrenColumnName, "IPRecords"
            //    )]
            [ScaffoldColumn(false)]
            [Display(Order = 400000, ResourceType = typeof(Resources.IPRecordSummaryResource), Name = "IPRecords")]
            public virtual ICollection<IPRecord> IPRecords { get; set; }


            //[ScaffoldColumn(false)]
            //[Display(Order = 400000, ResourceType = typeof(Resources.IPRecordSummaryResource), Name = "IPMemberAccess")]
            //public virtual IPMemberAccess IPMemberAccess { get; set; }

        }
    }
}