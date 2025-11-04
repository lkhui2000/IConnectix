namespace DataModels.VendorW88Model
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "Error")]
    [MetadataType(typeof(Metadata.Meta88Error))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class Error { }

    namespace Metadata
    {
        public abstract class Meta88Error
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "Description")]
            public string Description { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "APILogs")]
            public virtual ICollection<APILog> APILogs { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "Balances")]
            public virtual ICollection<Balance> Balances { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "Members")]
            public virtual ICollection<Member> Members { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "Transfers")]
            public virtual ICollection<Transfer> Transfers { get; set; }
        }
    }
}