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

    [MetadataType(typeof(Metadata.MetadataBM1GameProviderDomainPrefix))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.BM1Resource), Name = "GameProviderDomainPrefixe")]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BM1GameProviderDomainPrefix
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBM1GameProviderDomainPrefix
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BM1Resource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BM1Resource), Name = "GameProvider")]
            public virtual BM1GameProvider GameProvider { get; set; }
            public int GameProviderID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BM1Resource), Name = "Action")]
            public string Action { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BM1Resource), Name = "DomainPrefix")]
            public string DomainPrefix { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BM1Resource), Name = "Type")]
            public string type { get; set; }

            
        }
    }
}