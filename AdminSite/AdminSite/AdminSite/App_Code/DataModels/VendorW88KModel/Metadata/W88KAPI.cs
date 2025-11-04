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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88KResource), Name = "W88KAPI")]
    [MetadataType(typeof(Metadata.MetaW88KAPI))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class W88KAPI { }

    namespace Metadata
    {
        public abstract class MetaW88KAPI
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88KResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88KResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.W88KResource), Name = "Value")]
            public string Value { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88KResource), Name = "Description")]
            public string Description { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.W88KResource), Name = "HttpMethod")]
            public string HttpMethod { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88KResource), Name = "RegisterInput")]
            public string RegisterInput { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.W88KResource), Name = "Errors")]
            public virtual ICollection<W88KError> Errors { get; set; }
        }
    }
}