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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "GameList")]
    [MetadataType(typeof(Metadata.Meta88GameList))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class GameList { }

    namespace Metadata
    {
        [DisplayColumn("MapName", "MapName", false)]
        public abstract class Meta88GameList
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "DefaultCode")]
            public string Code { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "IOSCode")]
            public string IOSCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "AndriodCode")]
            public string AndriodCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "WinPhoneCode")]
            public string WinPhoneCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "Name")]
            public string Name { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "MapName")]
            public string MapName { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "Names")]
            public string Names { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "IsMobileGame")]
            public Nullable<bool> IsMobileGame { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "Description")]
            public string Description { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "GID")]
            public string GID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "TypeCode")]
            public string TypeCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "IsDeleted")]
            public Nullable<int> IsDeleted { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88Resource), Name = "IsEnabled")]
            public Nullable<int> IsEnabled { get; set; }

            [Display(Order = 15000, ResourceType = typeof(Resources.W88Resource), Name = "GameTypeID")]
            public long GameTypeID { get; set; }

            [Display(Order = 16000, ResourceType = typeof(Resources.W88Resource), Name = "GameProviderID")]
            public long GameProviderID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.W88Resource), Name = "JackpotGroupID")]
            public Nullable<long> JackpotGroupID { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.W88Resource), Name = "GameProvider")]
            public virtual GameProvider GameProvider { get; set; }

            [Display(Order = 19000, ResourceType = typeof(Resources.W88Resource), Name = "GameType")]
            public virtual GameType GameType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.W88Resource), Name = "JackpotGroup")]
            public virtual JackpotGroup JackpotGroup { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.W88Resource), Name = "CustomGameLists")]
            public virtual ICollection<CustomGameList> CustomGameLists { get; set; }
        }
    }
}