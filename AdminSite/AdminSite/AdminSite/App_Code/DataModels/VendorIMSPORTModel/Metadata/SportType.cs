namespace DataModels.VendorIMSPORTModel
{
    using GameCenter;
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.Extensions;
    using IConnectix.CommonLibrary.Helpers;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "SportType")]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    [MetadataType(typeof(Metadata.MetaSportType))]
    public partial class IMSPORTSportType
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Type);
        }
    }

    namespace Metadata
    {
        public abstract class MetaSportType
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Name")]
            public string Type { get; set; }
        }
    }
}