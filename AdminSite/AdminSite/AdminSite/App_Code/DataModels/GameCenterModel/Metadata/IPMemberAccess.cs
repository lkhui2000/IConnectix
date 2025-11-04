namespace DataModels.GameCenterModel
{
    using DataModels.GameCenterModel.Metadata;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IPMemberAccessResource), Name = "IPMemberAccess")]
    [AllowDelete(false)]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [MetadataType(typeof(MetaIPMemberAccess))]
    public partial class IPMemberAccess
    {
        public override string ToString()
        {
            return string.Format("{0} ( {1} )", this.Member, this.RecordCounts);
        }
    }

    namespace Metadata
    {

        public abstract class MetaIPMemberAccess
        {



            [Display(Order = 100000, ResourceType = typeof(Resources.IPMemberAccessResource), Name = "Member")]
            public virtual Member Member { get; set; }
            public int MemberID { get; set; }




            [Display(Order = 200000, ResourceType = typeof(Resources.IPMemberAccessResource), Name = "IP")]
            public virtual IP IP { get; set; }
            public string IPAddress { get; set; }




            [UIHint("ReferChildren", null
                , UIHintParams.ReferChildrenChildrenColumnName, "IPRecords"
                )]
            [Display(Order = 300000, ResourceType = typeof(Resources.IPMemberAccessResource), Name = "RecordCounts")]
            public Nullable<int> RecordCounts { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<IPRecord> IPRecords { get; set; }


            //[ScaffoldColumn(false)]

            //[Display(Order = 400000, ResourceType = typeof(Resources.IPMemberAccessResource), Name = "IPRecordSummaries")]
            //public virtual ICollection<IPRecordSummary> IPRecordSummaries { get; set; }

        }
    }
}