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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "OddsStyle")]
    [MetadataType(typeof(Metadata.Meta88OddsStyle))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class OddsStyle { }

    namespace Metadata
    {
        public abstract class Meta88OddsStyle
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "Code")]
            public int Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "Description")]
            public string Description { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "Members")]
            public virtual ICollection<Member> Members { get; set; }
        }
    }
}