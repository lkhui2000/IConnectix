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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "GameProviderDomainPrefixes")]
    [MetadataType(typeof(Metadata.MetadataBMGameProviderDomainPrefix))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMGameProviderDomainPrefix
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetadataBMGameProviderDomainPrefix
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 1001, ResourceType = typeof(Resources.BMResource), Name = "GameProvider")]
            public virtual BMGameProvider GameProvider { get; set; }
            public Nullable<int> GameProviderID { get; set; }

            [Display(Order = 1002, ResourceType = typeof(Resources.BMResource), Name = "Action")]
            public string Action { get; set; }

            [Display(Order = 1003, ResourceType = typeof(Resources.BMResource), Name = "DomainPrefix")]
            public string DomainPrefix { get; set; }

            [Display(Order = 1004, ResourceType = typeof(Resources.BMResource), Name = "Type")]
            public string type { get; set; }

        }
    }
}