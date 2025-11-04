namespace DataModels.VendorBMModel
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

    [LocalizeDisplayName(ResourceType = typeof(Resources.BMResource), Name = "Account")]
    [MetadataType(typeof(Metadata.MetaBMAccount))]
    [AllowDelete(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowUpdate(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    [AllowInsert(Authorizations.Admin_Support_Vendors_AddEditDeleteAccount)]
    public partial class BMAccount : IEntityInsertable, IEntityDeletable, IEntityUpdatable, IAuditable
    {
        public void Inserting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("BM", this.Name, this.Active, 480, 0, true, false, "");            
        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("BM", this.Name, false, 480, 0, true, false, "");
            
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("BM", this.Name, this.Active, 480, 0, true, false, "");

        }
    }

    namespace Metadata
    {

        public abstract class MetaBMAccount
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.BMResource), Name = "Name")]
            public string Name { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.BMResource), Name = "AgentNo")]
            public string AgentNo { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.BMResource), Name = "AgentPassword")]
            public string AgentPassword { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.BMResource), Name = "Active")]
            public bool Active { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 5000, ResourceType = typeof(Resources.BMResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 6000, ResourceType = typeof(Resources.BMResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 7000, ResourceType = typeof(Resources.BMResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            [Display(Order = 8000, ResourceType = typeof(Resources.BMResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            public virtual ICollection<BMGameProvider> GameProviders { get; set; }

            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert | PageTemplate.List)]
            public virtual ICollection<BMMember> Members { get; set; }
        }
    }
}