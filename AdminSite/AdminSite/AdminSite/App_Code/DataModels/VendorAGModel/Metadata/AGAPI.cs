namespace DataModels.VendorAGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "AGAPI")]
    [MetadataType(typeof(Metadata.MetaAGAPI))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class AGAPI { }

    namespace Metadata
    {
        public abstract class MetaAGAPI
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "RegisterURL")]
            public string RegisterURL { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "RegisterInput")]
            public string RegisterInput { get; set; }
        }
    }
}