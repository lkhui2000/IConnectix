namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "CurrencyList")]
    [MetadataType(typeof(Metadata.MetadataBMCurrency))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCurrency
    {
    }

    namespace Metadata
    {
        public abstract class MetadataBMCurrency
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "Code")]
            public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMResource), Name = "Description")]
            public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMResource), Name = "MapCode")]
            public string MapCode { get; set; }

             [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 4000, ResourceType = typeof(Resources.BMResource), Name = "Member")]
            public virtual ICollection<BMMember> Members { get; set; }
        }
    }
}