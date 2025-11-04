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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "ChipClass")]
    [MetadataType(typeof(Metadata.MetaBMCChipClass))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCChipClass
    {
    }

    namespace Metadata
    {
        public abstract class MetaBMCChipClass
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "Kind")]
            public int kind { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "Context")]
            public string context { get; set; }
        }
    }
}