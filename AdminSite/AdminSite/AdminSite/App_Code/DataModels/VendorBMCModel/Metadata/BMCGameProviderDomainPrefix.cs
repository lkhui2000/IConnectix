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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "GameProviderDomainPrefix")]
    [MetadataType(typeof(Metadata.MetaBMCGameProviderDomainPrefix))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCGameProviderDomainPrefix
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBMCGameProviderDomainPrefix
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "GameProviderID")]
            public int GameProviderID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "Action")]
            public string Action { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "DomainPrefix")]
            public string DomainPrefix { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "Type")]
            public string Type { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "GameProvider")]
            public virtual BMCGameProvider GameProvider { get; set; }
        }
    }
}