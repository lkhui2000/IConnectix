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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "Balance")]
    [MetadataType(typeof(Metadata.MetaBMCBalance))]
    [AllowDelete(false)]
    [AllowUpdate(false)]
    [AllowInsert(false)]
    public partial class BMCBalance
    {
        public override string ToString()
        {
            return String.Format("{0}", this.ID);
        }
    }

    namespace Metadata
    {
        public abstract class MetaBMCBalance
        {
            [ScaffoldColumn(true)]
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "ID")]
            public long ID { get; set; }

            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "RefID")]
            public string RefID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "Amount")]
            public decimal Amount { get; set; }

            [FilterUIHint("ForeignKeyMultipleWhere", null, FilterHintParams.ForeignKeyMultipleWherePropertyName, "UserName")]
            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "Member")]
            public virtual BMCMember Member { get; set; }
            public int MemberID { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            
        }
    }
}