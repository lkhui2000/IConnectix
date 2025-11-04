namespace DataModels.VendorAGModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.AGResource), Name = "Accounts")]
    [MetadataType(typeof(Metadata.MetaAGAccount))]
    [AllowDelete(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowUpdate(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowInsert(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    public partial class Account : IAuditable, IEntityInsertable, IEntityUpdatable, IEntityDeletable 
    {
        public void Deleting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("AG", this.AccountName, false, -240, 0, true, true, "");
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {

        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("AG", this.AccountName, this.Active ?? false, -240, 0, true, true, "");
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            var i = new GameVendorIntegrator();
            if (i.VendorAccountNameAppliedByOtherVendor("AG", this.AccountName))
                throw new InvalidOperationException("Account Name applied");
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("AG", this.AccountName, this.Active ?? false, -240, 0, true, true, "");
        }
    }


    namespace Metadata
    {
        public abstract class MetaAGAccount
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.AGResource), Name = "AccountID")]
            public long AccountID { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.AGResource), Name = "AccountName")]
            public string AccountName { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.AGResource), Name = "CAgent")]
            public string CAgent { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.AGResource), Name = "Domain")]
            public string Domain { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 5000, ResourceType = typeof(Resources.AGResource), Name = "Port")]
            public string Port { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 6000, ResourceType = typeof(Resources.AGResource), Name = "DESKey")]
            public string DESKey { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7000, ResourceType = typeof(Resources.AGResource), Name = "MD5Key")]
            public string MD5Key { get; set; }
            
            [Display(Order = 8000, ResourceType = typeof(Resources.AGResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.AGResource), Name = "LocalFTPDirectoryUrl")]
            public string LocalFTPDirectoryUrl { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.AGResource), Name = "FTPUrl")]
            public string FTPUrl { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.AGResource), Name = "FTPUserName")]
            public string FTPUserName { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12000, ResourceType = typeof(Resources.AGResource), Name = "FTPPassword")]
            public string FTPPassword { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 13000, ResourceType = typeof(Resources.AGResource), Name = "DepositNo")]
            public string DepositNo { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 14000, ResourceType = typeof(Resources.AGResource), Name = "WithdrawalNo")]
            public string WithdrawalNo { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 15000, ResourceType = typeof(Resources.AGResource), Name = "SID")]
            public string SID { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 16000, ResourceType = typeof(Resources.AGResource), Name = "Dm")]
            public string Dm { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 17000, ResourceType = typeof(Resources.AGResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 18000, ResourceType = typeof(Resources.AGResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 19000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 20000, ResourceType = typeof(Resources.AGResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [Display(Order = 21000, ResourceType = typeof(Resources.AGResource), Name = "Members")]
            public virtual ICollection<Member> Members { get; set; }
        }
    }
}