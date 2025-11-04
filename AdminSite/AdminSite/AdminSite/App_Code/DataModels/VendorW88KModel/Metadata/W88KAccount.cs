namespace DataModels.VendorW88KModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.W88KResource), Name = "Account")]
    [MetadataType(typeof(Metadata.MetaW88KAccount))]
    [AllowDelete(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowUpdate(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowInsert(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    public partial class W88KAccount : IEntityUpdatable, IEntityInsertable, IEntityDeletable
    {
        public void Deleting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("W88K", this.Name, false, 480, 0, true, true, "");
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("W88K", this.Name, this.Active ?? false, 480, 0, true, true, "");
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            var i = new GameVendorIntegrator();
            if (i.VendorAccountNameAppliedByOtherVendor("W88K", this.Name))
                throw new InvalidOperationException("Account Name applied");
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("W88K", this.Name, this.Active ?? false, 480, 0, true, true, "");
        }
    }

    namespace Metadata
    {
        public abstract class MetaW88KAccount
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.W88KResource), Name = "ID")]
            public long ID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.W88KResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.W88KResource), Name = "OperatorID")]
            public string OperatorID { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.W88KResource), Name = "SecretKey")]
            public string SecretKey { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.W88KResource), Name = "SiteCode")]
            public string SiteCode { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.W88KResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.W88KResource), Name = "WalletAPI")]
            public string WalletAPI { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.W88KResource), Name = "HistoryAPI")]
            public string HistoryAPI { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.W88KResource), Name = "APIRegisterInput")]
            public string APIRegisterInput { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.W88KResource), Name = "LoaderDomain")]
            public string LoaderDomain { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.W88KResource), Name = "FunLoaderURL")]
            public string FunLoaderURL { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.W88KResource), Name = "ProductCode")]
            public string ProductCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.W88KResource), Name = "GameCode")]
            public string GameCode { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.W88KResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.W88KResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.W88KResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.W88KResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.W88KResource), Name = "Members")]
            public virtual ICollection<W88KMember> Members { get; set; }
        }
    }
}