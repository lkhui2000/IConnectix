namespace DataModels.VendorASGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.ASGResource), Name = "BetStatus")]
    [MetadataType(typeof(Metadata.MetaBetStatus))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class BetStatu
    {
        public override string ToString()
        {
            return String.Format("{0}", this.Name);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBetStatus
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public int ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "Name")]
            public string Name { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistory> BetHistories { get; set; }
        }
    }
}