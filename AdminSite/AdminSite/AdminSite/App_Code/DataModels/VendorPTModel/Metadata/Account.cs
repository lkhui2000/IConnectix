namespace DataModels.VendorPTModel
{
    using DataModels.VendorPTModel.Metadata;
    using GameCenter;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;




    [MetadataType(typeof(MetaAccount))]
    public partial class Account : IEntityInsertable, IEntityUpdatable, IEntityDeletable
    {
        public void Inserting(object sender, EntityChangingEventArg args)
        {
            //testetes
            var i = new GameVendorIntegrator();
            if (i.VendorAccountNameAppliedByOtherVendor("PT", this.Name))
                throw new InvalidOperationException("Account Name applied");
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("PT", this.Name, this.Active ?? false, 480, 0, true, true, "");

        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("PT", this.Name, this.Active ?? false, 480, 0, true, true, "");

        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("PT", this.Name, false, 480, 0, true, true, "");
        }
    }

    namespace Metadata
    {

        public abstract class MetaAccount
        {

            [Display(Order = 1000, ResourceType = typeof(Resources.PTResource), Name = "AccountName")]
            public string Name { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.PTResource), Name = "ClientName")]
            public string ClientName { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.PTResource), Name = "MerchantCode")]
            public string MerchantCode { get; set; }

            [Display(Order = 4000, ResourceType = typeof(Resources.PTResource), Name = "ApiUrl")]
            public string ApiUrl { get; set; }

            [ScaffoldColumn(false)]
            public string MemberUri { get; set; }

            [ScaffoldColumn(false)]
            public string AnonmyousUri { get; set; }

            [Display(Order = 5000, ResourceType = typeof(Resources.PTResource), Name = "FilePath")]
            public string FilePath { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<System.DateTime> CreatedDate { get; set; }

            [ScaffoldColumn(false)]
            public Nullable<System.DateTime> UpdatedDate { get; set; }

            [ScaffoldColumn(false)]
            public byte[] Version { get; set; }

            [Display(Order = 6000, ResourceType = typeof(Resources.PTResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<BettingDataFile> BettingDataFiles { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }

        }
    }
}