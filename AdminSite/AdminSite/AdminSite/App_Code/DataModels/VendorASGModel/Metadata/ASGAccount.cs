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

    [LocalizeDisplayName(ResourceType = typeof(Resources.IBCResource), Name = "Account")]
    [MetadataType(typeof(Metadata.MetaASGAccount))]
    public partial class ASGAccount : IEntityInsertable, IEntityDeletable, IEntityUpdatable
    {
        public void Deleting(object sender, EntityChangingEventArg args)
        {

        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("ASG", this.AccountName, false, -240, 0, true, true, "");
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {

        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("ASG", this.AccountName, this.Active ?? false, -240, 0, true, true, "");
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            var i = new GameVendorIntegrator();
            if (i.VendorAccountNameAppliedByOtherVendor("ASG", this.AccountName))
                throw new InvalidOperationException("Account Name applied");
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("ASG", this.AccountName, this.Active ?? false, -240, 0, true, true, "");
        }

        public override string ToString()
        {
            return String.Format("{0}", this.AccountName);
        }
    }

    namespace Metadata
    {
        public abstract class MetaASGAccount
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public string AccountName { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public string VendorID { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "VersionKey")]
            public Nullable<long> VersionKey { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.IBCResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<APIUrl> APIUrls { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }
        }
    }
}