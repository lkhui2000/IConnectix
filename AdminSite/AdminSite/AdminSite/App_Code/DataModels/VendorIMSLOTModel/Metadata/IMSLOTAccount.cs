namespace DataModels.VendorIMSLOTModel
{
    using DataModels.VendorIMSLOTModel.Metadata;
    using GameCenter;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    [MetadataType(typeof(MetaIMSLOTAccount))]
    public partial class IMSLOTAccount : IEntityInsertable, IEntityDeletable, IEntityUpdatable, IAuditable
    {
        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMSLOT", this.Name, this.Active ?? false, 480, 0, true, false, "");          
        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMSLOT", this.Name, this.Active ?? false, 480, 0, true, false, "");
            
        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMSLOT", this.Name, false, 480, 0, true, false, "");            
        }
    }

    namespace Metadata
    {
        public abstract class MetaIMSLOTAccount
        {



            public string Name { get; set; }

            public string ClientName { get; set; }

            public string MerchantCode { get; set; }

            public string ApiUrl { get; set; }

            public string MemberUri { get; set; }

            public string AnonmyousUri { get; set; }

            public string FilePath { get; set; }

            public Nullable<System.DateTime> CreatedDate { get; set; }

            public Nullable<System.DateTime> UpdatedDate { get; set; }

            public byte[] Version { get; set; }

            public Nullable<bool> Active { get; set; }


            public string CreatedBy { get; set; }

            public string UpdatedBy { get; set; }
            public virtual ICollection<IMSLOTBettingDataFile> BettingDataFiles { get; set; }
            public virtual ICollection<IMSLOTMember> Members { get; set; }
        }
    }

}