namespace DataModels.VendorIMKENOModel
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
    [MetadataType(typeof(Metadata.MetaIMKENOAccount))]
    public partial class IMKENOAccount : IEntityInsertable, IEntityDeletable, IEntityUpdatable
    {
        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMKENO", this.AccountName, this.Active, 480, 0, true, true, "");

        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {
            throw new NotImplementedException();
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMKENO", this.AccountName, false, 480, 0, true, true, "");

        }

        public void Inserting(object sender, EntityChangingEventArg args)
        {
            var i = new GameVendorIntegrator();
            if (i.VendorAccountNameAppliedByOtherVendor("IMKENO", this.AccountName))
                throw new InvalidOperationException("Account Name applied");
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IMKENO", this.AccountName, this.Active, 480, 0, true, true, "");

        }

        public override string ToString()
        {
            return String.Format("{0}", this.AccountName);
        }
    }

    namespace Metadata
    {
        public abstract class MetaIMKENOAccount
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.IBCResource), Name = "AccountName")]
            public string AccountName { get; set; }

            [Display(Order = 2000, ResourceType = typeof(Resources.IBCResource), Name = "ID")]
            public string MerchantCode { get; set; }

            [Display(Order = 3000, ResourceType = typeof(Resources.IBCResource), Name = "Active")]
            public bool Active { get; set; }

            [UIHint("Datetime", null, UIHintParams.AdjustAccordingEnvironmentTimezone, false)]
            [Display(Order = 4000, ResourceType = typeof(Resources.IMKENOResource), Name = "LastGetBetHistoryDate")]
            public Nullable<System.DateTime> LastGetBetHistoryDate { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOAPIUrl> APIUrls { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOBetHistory> BetHistories { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<IMKENOMember> Members { get; set; }
        }

    }
}