namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "GameProvider")]
    [MetadataType(typeof(Metadata.MetadataBMGameProvider))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMGameProvider
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBMGameProvider
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 1001, ResourceType = typeof(Resources.BMResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 1002, ResourceType = typeof(Resources.BMResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 1003, ResourceType = typeof(Resources.BMResource), Name = "WebDomain")]
            public string WebDomain { get; set; }

            [Display(Order = 1004, ResourceType = typeof(Resources.BMResource), Name = "Account")]
            public virtual BMAccount Account { get; set; }
            public string AccountName { get; set; }

            [Display(Order = 1005, ResourceType = typeof(Resources.BMResource), Name = "Type")]
            public string Type { get; set; }

             [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 1006, ResourceType = typeof(Resources.BMResource), Name = "BetHistory")]
            public virtual ICollection<BMBetHistory_Lottery> BetHistory_Lottery { get; set; }

             [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 1007, ResourceType = typeof(Resources.BMResource), Name = "GameProviderDomainPrefixes")]
            public virtual ICollection<BMGameProviderDomainPrefix> GameProviderDomainPrefixes { get; set; }
        }
    }
}