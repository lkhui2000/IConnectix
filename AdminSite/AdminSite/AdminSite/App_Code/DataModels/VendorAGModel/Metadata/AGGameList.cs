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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "AGGameList")]
    [MetadataType(typeof(Metadata.MetaAGGameList))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class AGGameList { }

    namespace Metadata
    {
        [DisplayColumn("Name", "Name", false)]
        public abstract class MetaAGGameList
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "IndividualCode")]
            public int IndividualCode { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "IndependentCode")]
            public Nullable<int> IndependentCode { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "Names")]
            public string Names { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "XMLGameType")]
            public string XMLGameType { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "Remarks")]
            public string Remarks { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.AGResource), Name = "GameTypeID")]
            public Nullable<long> GameTypeID { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.AGResource), Name = "IsDeleted")]
            public bool IsDeleted { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.AGResource), Name = "IsEnabled")]
            public bool IsEnabled { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.AGResource), Name = "IsReleased")]
            public bool IsReleased { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.AGResource), Name = "InclMobileWeb")]
            public Nullable<bool> InclMobileWeb { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.AGResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.AGResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 17000, ResourceType = typeof(Resources.AGResource), Name = "CustomGameLists")]
            public virtual ICollection<AGCustomGameList> CustomGameLists { get; set; }

            [Display(Order = 18000, ResourceType = typeof(Resources.AGResource), Name = "GameType")]
            public virtual AGGameType GameType { get; set; }
        }
    }
}