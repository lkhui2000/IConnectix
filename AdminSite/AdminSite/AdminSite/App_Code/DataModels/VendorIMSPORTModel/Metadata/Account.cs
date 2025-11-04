namespace DataModels.VendorIMSPORTModel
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
    [MetadataType(typeof(Metadata.MetaIMSPORTAccount))]
    public partial class IMSPORTAccount : IEntityInsertable, IEntityDeletable, IEntityUpdatable
    {
        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMSPORT", this.AccountName, this.Active, -240, 0, true, true, "");

        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {
            throw new NotImplementedException();
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMSPORT", this.AccountName, false, -240, 0, true, true, "");

        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            var i = new GameVendorIntegrator();
            if (i.VendorAccountNameAppliedByOtherVendor("IMSPORT", this.AccountName))
                throw new InvalidOperationException("Account Name applied");
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMSPORT", this.AccountName, this.Active, -240, 0, true, true, "");

        }

        public override string ToString()
        {
            return String.Format("{0}", this.AccountName);
        }
    }

    namespace Metadata
    {
        public abstract class MetaIMSPORTAccount
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public string AccountName { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public string AccessKey { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Active")]
            public bool Active { get; set; }

            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 4000, ResourceType = typeof(Resources.IMKENOResource), Name = "LastGetBetHistoryDate")]
            public Nullable<System.DateTime> LastGetBetHistoryDate { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTAPIUrl> APIUrls { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTBetHistory> BetHistories { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<IMSPORTMember> Members { get; set; }
        }

    }
}