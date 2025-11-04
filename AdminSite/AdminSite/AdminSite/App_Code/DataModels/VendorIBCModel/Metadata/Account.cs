namespace DataModels.VendorIBCModel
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
    [MetadataType(typeof(Metadata.MetaAccount))]
    public partial class Account : IEntityInsertable, IEntityUpdatable, IEntityDeletable
    {
        public void Inserting(object sender, EntityChangingEventArg args)
        {
            var i = new GameVendorIntegrator();
            if (i.VendorAccountNameAppliedByOtherVendor("IBC", this.AccountName))
                throw new InvalidOperationException("Account Name applied");
        }

        public void Inserted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IBC", this.AccountName, this.Active ?? false, -240, 0, true, true, "");
        }

        public void Updating(object sender, EntityChangingEventArg args)
        {
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IBC", this.AccountName, this.Active ?? false, -240, 0, true, true, "");

        }

        public void Deleting(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Deleted(object sender, EntityChangedEventArg args)
        {
            var i = new GameVendorIntegrator();
            i.UpdateVendorAccount("IBC", this.AccountName, false, -240, 0, true, true, "");
        }

        public override string ToString()
        {
            return String.Format("{0}", this.AccountName);
        }
    }

    namespace Metadata
    {
        public abstract class MetaAccount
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
            public virtual ICollection<Member> Members { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<APIUrl> APIUrls { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetCasinoDetail> BetHistoryBetCasinoDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetDetail> BetHistoryBetDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetHorseDetail> BetHistoryBetHorseDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetLiveCasinoDetail> BetHistoryBetLiveCasinoDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetNumberDetail> BetHistoryBetNumberDetails { get; set; }
            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryBetVirtualSportDetail> BetHistoryBetVirtualSportDetails { get; set; }
        }
    }
}