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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "API")]
    [MetadataType(typeof(Metadata.Meta88API))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class API { }

    namespace Metadata
    {
        public abstract class Meta88API
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "RegisterURL")]
            public string RegisterURL { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "RegisterInput")]
            public string RegisterInput { get; set; }
        }
    }
}