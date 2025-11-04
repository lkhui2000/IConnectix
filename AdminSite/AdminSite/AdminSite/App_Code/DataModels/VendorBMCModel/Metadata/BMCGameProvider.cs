namespace DataModels.VendorBMCModel
{
    using DynamicData.WebControls;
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "GameProvider")]
    [MetadataType(typeof(Metadata.MetaBMCGameProvider))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCGameProvider
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBMCGameProvider
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "WebDomain")]
            public string WebDomain { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "Account")]
            public virtual BMCAccount Account { get; set; }
            public string AccountName { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BMCResource), Name = "Type")]
            public string Type { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.BMCResource), Name = "BetHistory")]
            public virtual ICollection<BMCCasino_BetHistory> Casino_BetHistory { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BMCResource), Name = "GameProviderDomainPrefix")]
            public virtual ICollection<BMCGameProviderDomainPrefix> GameProviderDomainPrefixes { get; set; }
        }
    }
}