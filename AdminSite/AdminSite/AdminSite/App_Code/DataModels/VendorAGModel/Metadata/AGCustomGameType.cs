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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "AGCustomGameType")]
    [MetadataType(typeof(Metadata.MetaAGCustomGameType))]
    [AllowDelete(true)]
    [AllowUpdate(true)]
    [AllowInsert(true)]
    public partial class AGCustomGameType { }

    namespace Metadata
    {
        public abstract class MetaAGCustomGameType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "Code")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "Names")]
            public string Names { get; set; }            

            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "CustomGameLists")]
            public virtual ICollection<AGCustomGameList> CustomGameLists { get; set; }
        }
    }
}