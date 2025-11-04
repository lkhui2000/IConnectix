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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "GameProvider")]
    [MetadataType(typeof(Metadata.Meta88GameProvider))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class GameProvider { }

    namespace Metadata
    {
        public abstract class Meta88GameProvider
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
            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "WebDomain")]
            public string WebDomain { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "MobileDomain")]
            public string MobileDomain { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "MiniDomain")]
            public string MiniDomain { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "WebFunDomain")]
            public string WebFunDomain { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "MobileFunDomain")]
            public string MobileFunDomain { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "AccountID")]
            public long AccountID { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "ProviderType")]
            public string Type { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "JackpotURL")]
            public string JackpotURL { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "IsEnabled")]
            public Nullable<bool> IsEnabled { get; set; }

            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "IsMobileEnabled")]
            public Nullable<bool> IsMobileEnabled { get; set; }

            [Display(Order = 14000, ResourceType = typeof(Resources.W88Resource), Name = "StartDate")]
            public Nullable<System.DateTime> StartDate { get; set; }

            [Display(Order = 15000, ResourceType = typeof(Resources.W88Resource), Name = "EndDate")]
            public Nullable<System.DateTime> EndDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.W88Resource), Name = "Account")]
            public virtual Account Account { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.W88Resource), Name = "BetHistorySlots")]
            public virtual ICollection<BetHistorySlot> BetHistorySlots { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.W88Resource), Name = "GameLists")]
            public virtual ICollection<GameList> GameLists { get; set; }
        }
    }
}