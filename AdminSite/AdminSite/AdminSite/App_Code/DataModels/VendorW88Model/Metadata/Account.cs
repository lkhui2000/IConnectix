namespace DataModels.VendorW88Model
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88Resource), Name = "Account")]
    [MetadataType(typeof(Metadata.Meta88Account))]
    [AllowDelete(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowUpdate(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowInsert(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    public partial class Account : IEntityInsertable, IEntityDeletable, IEntityUpdatable
    {
        public void Deleting(object sender, EntityChangingEventArg args)
        {

        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("W88", this.Name, false, 480, 0, true, true, "");
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {

        }

        public void Updated(object sender, EntityChangedEventArg args)
        {

            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("W88", this.Name, this.Active ?? false, 480, 0, true, true, "");
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            var i = new GameVendorIntegrator();
            if (i.VendorAccountNameAppliedByOtherVendor("W88", this.Name))
                throw new InvalidOperationException("Account Name applied");
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("W88", this.Name, this.Active ?? false, 480, 0, true, true, "");
        }
    }

    namespace Metadata
    {
        public abstract class Meta88Account
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88Resource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.W88Resource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.W88Resource), Name = "MerchID")]
            public string MerchID { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88Resource), Name = "MerchPwd")]
            public string MerchPwd { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88Resource), Name = "Active")]
            public Nullable<bool> Active { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88Resource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88Resource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.W88Resource), Name = "WalletDomain")]
            public string WalletDomain { get; set; }

            [Display(Order = 11000, ResourceType = typeof(Resources.W88Resource), Name = "Members")]
            public virtual ICollection<Member> Members { get; set; }

            [Display(Order = 12000, ResourceType = typeof(Resources.W88Resource), Name = "GameProviders")]
            public virtual ICollection<GameProvider> GameProviders { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88Resource), Name = "BetHistorySlots")]
            public virtual ICollection<BetHistorySlot> BetHistorySlots { get; set; }
        }
    }
}