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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IPResource), Name = "IP")]
    [MetadataType(typeof(MetaIP))]
    [AllowDelete(false)]
    [AllowInsert(false)]
    public partial class IP
    {
    }

    namespace Metadata
    {

        //[EntityUIHint("DetailAndList")]
        [DisplayColumn("Address", "CreatedDate", true)]
        public abstract class MetaIP
        {
            [FilterUIHint("Where")]
            [Display(Order = 100000, ResourceType = typeof(Resources.IPResource), Name = "Address")]
            public string Address { get; set; }


            [Display(Order = 200000, ResourceType = typeof(Resources.IPResource), Name = "Country")]
            public string Country { get; set; }


            [Display(Order = 300000, ResourceType = typeof(Resources.IPResource), Name = "Region")]
            public string Region { get; set; }


            [Display(Order = 400000, ResourceType = typeof(Resources.IPResource), Name = "City")]
            public string City { get; set; }

            [UIHint("ListChildren")]
            [Display(Order = 410000, ResourceType = typeof(Resources.IPResource), Name = "IPMemberAccesses")]
            public virtual ICollection<IPMemberAccess> IPMemberAccesses { get; set; }


            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [Display(Order = 420000, ResourceType = typeof(Resources.IPResource), Name = "RawData")]
            public string RawData { get; set; }



            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [Display(Order = 430000, ResourceType = typeof(Resources.IPResource), Name = "IPServicerName")]
            public string IPServicerName { get; set; }


            [ScaffoldColumn(false)]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 500000, ResourceType = typeof(Resources.IPResource), Name = "IPRecords")]
            public virtual ICollection<IPRecord> IPRecords { get; set; }




    


            [ScaffoldColumn(false)]
            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "Member, IPAction, RecordCount"
                , UIHintParams.GridViewShowActionColumns, false
                , UIHintParams.GridViewShowGridHeader, true)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 600000, ResourceType = typeof(Resources.IPResource), Name = "IPRecordSummaries")]
            public virtual ICollection<IPRecordSummary> IPRecordSummaries { get; set; }



            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 700000, ResourceType = typeof(Resources.IPResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 800000, ResourceType = typeof(Resources.IPResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 900000, ResourceType = typeof(Resources.IPResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1000000, ResourceType = typeof(Resources.IPResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Payment> Payments { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberActionTrace> MemberActionTraces { get; set; }
        }
    }
}

