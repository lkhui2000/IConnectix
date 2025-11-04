namespace DataModels.VendorIMSPORTModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System.Linq;
    using DynamicData;

    [MetadataType(typeof(Metadata.MetaASGErrorLog))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "ErrorLog")]
    [AllowInsert(false)]
    [AllowDelete(false)]
    public partial class IMSPORTErrorLog : IAuditable
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public partial class MetaASGErrorLog
        {
            [ScaffoldColumn(true)]
            [Display(Order = 500, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 600, ResourceType = typeof(Resources.IBCResource), Name = "Message")]
            public string Message { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 700, ResourceType = typeof(Resources.IBCResource), Name = "Source")]
            public string Source { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 800, ResourceType = typeof(Resources.IBCResource), Name = "Detail")]
            public string Detail { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 900, ResourceType = typeof(Resources.IBCResource), Name = "RefTableName")]
            public string RefTableName { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "RefID")]
            public string RefID { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Application")]
            public string Application { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "LogLevel")]
            public string LogLevel { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "Resolved")]
            public Nullable<bool> Resolved { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "Remark")]
            public string Remark { get; set; }

            [FilterUIHint("DateRange")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit)]
            [Display(Order = 8000, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit)]
            [Display(Order = 9000, ResourceType = typeof(Resources.IBCResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }
        }
    }
}
