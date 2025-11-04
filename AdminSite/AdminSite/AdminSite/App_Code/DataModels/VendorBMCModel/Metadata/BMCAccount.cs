namespace DataModels.VendorBMCModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMCResource), Name = "Account")]
    [MetadataType(typeof(Metadata.MetaBMCAccount))]
    [AllowDelete(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowUpdate(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowInsert(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    public partial class BMCAccount : IEntityInsertable, IEntityDeletable, IEntityUpdatable, IAuditable
    {

        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("BMC", this.Name, this.Active, 480, 0, true, false, "");            
        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("BMC", this.Name, false, 480, 0, true, false, "");            
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("BMC", this.Name, this.Active, 480, 0, true, false, "");
        }
    }

    namespace Metadata 
    {
        public abstract class MetaBMCAccount
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.BMCResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMCResource), Name = "AgentNo")]
            public string AgentNo { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMCResource), Name = "AgentPassword")]
            public string AgentPassword { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMCResource), Name = "Active")]
            public bool Active { get; set; }


            [Display(Order = 5000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.BMCResource), Name = "CreatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string CreatedBy { get; set; }

            [Display(Order = 7000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedDate")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [Display(Order = 8000, ResourceType = typeof(Resources.BMCResource), Name = "UpdatedBy")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public string UpdatedBy { get; set; }

            [Display(Order = 9000, ResourceType = typeof(Resources.BMCResource), Name = "GameProviders")]
            public virtual ICollection<BMCGameProvider> GameProviders { get; set; }

            [Display(Order = 10000, ResourceType = typeof(Resources.BMCResource), Name = "Members")]
            public virtual ICollection<BMCMember> Members { get; set; }
        }

    }
}
