namespace DataModels.VendorW88KModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88KResource), Name = "W88KError")]
    [MetadataType(typeof(Metadata.MetaW88KError))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class W88KError { }

    namespace Metadata
    {
        public abstract class MetaW88KError
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88KResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88KResource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88KResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88KResource), Name = "APIID")]
            public long APIID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88KResource), Name = "API")]
            public virtual W88KAPI API { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88KResource), Name = "APILogs")]
            public virtual ICollection<W88KAPILog> APILogs { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88KResource), Name = "Balances")]
            public virtual ICollection<W88KBalance> Balances { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88KResource), Name = "Members")]
            public virtual ICollection<W88KMember> Members { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88KResource), Name = "Transfers")]
            public virtual ICollection<W88KTransfer> Transfers { get; set; }
        }
    }
}