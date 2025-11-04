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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "CurrencyList")]
    [MetadataType(typeof(Metadata.MetaBMCCurrency))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCCurrency
    {
    }

    namespace Metadata
    {
        public abstract class MetaBMCCurrency
         {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "Code")]
             public string Code { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "Description")]
             public string Description { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "MapCode")]
             public string MapCode { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "Members")]
             public virtual ICollection<BMCMember> Members { get; set; }
         }
    }
}