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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "CustomGameType")]
    [MetadataType(typeof(Metadata.Meta88CustomGameType))]
    [AllowDelete(true)]
    [AllowUpdate(true)]
    [AllowInsert(true)]
    public partial class CustomGameType { }

    namespace Metadata
    {
        [DisplayColumn("Name", "Name", false)]
        public abstract class Meta88CustomGameType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "Names")]
            public string Names { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "CustomGameLists")]
            public virtual ICollection<CustomGameList> CustomGameLists { get; set; }
        }
    }
}