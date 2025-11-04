namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;


    [MetadataType(typeof(Metadata.MetaVendor))]
    [AllowDelete(Authorizations.Admin_Support_Vendors_ViewCreateEditDeleteVendor)]
    [AllowInsert(Authorizations.Admin_Support_Vendors_ViewCreateEditDeleteVendor)]
    [AllowUpdate(Authorizations.Admin_Support_Vendors_ViewCreateEditDeleteVendor)]
    [LocalizeDisplayName(ResourceType = typeof(Resources.VendorResource), Name = "Vendor")]
    public partial class Vendor
    {
        public override string ToString()
        {
            return this.Code;
        }
    }

    namespace Metadata
    {
        public partial class MetaVendor
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.VendorResource), Name = "Code")]
            public string Code { get; set; }



            [Display(Order = 2000, ResourceType = typeof(Resources.VendorResource), Name = "Remarks")]
            public string Remarks { get; set; }



            [Display(Order = 3000, ResourceType = typeof(Resources.VendorResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }


            
            [UIHint("ListChildren", null,
                UIHintParams.ShowInsertChildren, false,
                UIHintParams.NavigationTarget, NavigationTarget.Self
                )]
            [Display(Order = 4000, ResourceType = typeof(Resources.VendorResource), Name = "VendorAccounts")]
            public virtual ICollection<VendorAccount> VendorAccounts { get; set; }



            [ScaffoldColumn(false)]
            [Display(Order = 4000, ResourceType = typeof(Resources.VendorResource), Name = "BetHistories")]
            public virtual ICollection<BetHistory> BetHistories { get; set; }
        }
 
    }
}