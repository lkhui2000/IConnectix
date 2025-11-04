namespace DataModels.OfflinePaymentGatewayModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;


    [LocalizeDisplayName(ResourceType = typeof(Resources.OPGCurrencyResource), Name = "Currency")]
    [MetadataType(typeof(Metadata.MetaCurrency))]
    [AllowDelete(false)]
    //[AllowInsert(false)]
    [AllowNavigation(false)]
    public partial class Currency : ICultureNamable
    {
        public override string ToString()
        {
            return this.GetCultureName();
        }
    }

    namespace Metadata
    {
        public partial class MetaCurrency
        {

            [FilterUIHint("Contains")]
            [Display(Order=100, ResourceType=typeof(Resources.OPGCurrencyResource), Name="Code")]
            public string Code { get; set; }



            [Display(Order = 400, ResourceType = typeof(Resources.OPGCurrencyResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }


            [FilterUIHint("Contains")]
            [Display(Order = 200, ResourceType = typeof(Resources.OPGCurrencyResource), Name = "Name")]
            public string Name { get; set; }


            [FilterUIHint("Contains")]
            [Display(Order = 300, ResourceType = typeof(Resources.OPGCurrencyResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BankAccount> BankAccounts { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<Transfer> Transfers { get; set; }

        }
    }

}