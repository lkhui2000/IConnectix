namespace DataModels.VendorBM1Model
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

    [MetadataType(typeof(Metadata.MetadataBM1GameProvider))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "GameProvider")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1GameProvider
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBM1GameProvider
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BM1Resource), Name = "WebDomain")]
            public string WebDomain { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BM1Resource), Name = "Account")]
            public virtual BM1Account Account { get; set; }
            public string AccountName { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BM1Resource), Name = "Type")]
            public string Type { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.BM1Resource), Name = "BetHistory")]
            public virtual ICollection<BM1BetHistory_Lottery> BetHistory_Lottery { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.BM1Resource), Name = "GameProviderDomainPrefixe")]
            public virtual ICollection<BM1GameProviderDomainPrefix> GameProviderDomainPrefixes { get; set; }
            
        }
    }
}