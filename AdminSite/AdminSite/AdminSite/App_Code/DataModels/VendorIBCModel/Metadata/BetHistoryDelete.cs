namespace DataModels.VendorIBCModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "BetHistoryDelete")]
    [MetadataType(typeof(Metadata.MetaBetHistoryDelete))]
    [AllowInsert(false)]
    [AllowUpdate(false)]
    [AllowDelete(false)]
    public partial class BetHistoryDelete
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        [DisplayColumn("ID", "ID", true)]
        public abstract class MetaBetHistoryDelete
        {
            [ScaffoldColumn(true)]
            [FilterUIHint("Where")]
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.IBCResource), Name = "LocalVersionKey")]
            public byte[] LocalVersionKey { get; set; }

            [FilterUIHint("Where")]
            [Display(Order = 6000, ResourceType = typeof(Resources.IBCResource), Name = "trans_id")]
            public Nullable<long> trans_id { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.IBCResource), Name = "Member")]
            public string vendor_member_id { get; set; }
        }
    }
}