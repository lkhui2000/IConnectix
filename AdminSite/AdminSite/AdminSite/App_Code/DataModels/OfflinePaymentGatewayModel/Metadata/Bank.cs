namespace DataModels.OfflinePaymentGatewayModel
{
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DataAnnotations;
    

    [MetadataType(typeof(Metadata.MetaBank))]
    [AllowDelete(false)]
    [AllowNavigation(false)]
    public partial class Bank : ICultureNamable
    {
        public override string ToString()
        {
            return string.Format("{1}", this.Code, this.GetCultureName());
        } 
    }

    namespace Metadata
    {

        public partial class MetaBank
        {
            [Display(Order = 1000, ResourceType = typeof(Resources.OPGBankResource), Name = "Code")]
            public string Code { get; set; }


            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.OPGBankResource), Name = "Name")]
            public string Name { get; set; }


            [FilterUIHint("Contains")]
            [UIHint("Names")]
            [Display(Order = 3000, ResourceType = typeof(Resources.OPGBankResource), Name = "Names")]
            public string Names { get; set; }


            [Display(Order = 4000, ResourceType = typeof(Resources.OPGBankResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }


            [FilterUIHint("Contains")]
            [ScaffoldColumn(false)]
            [Display(Order = 5000, ResourceType = typeof(Resources.OPGBankResource), Name = "Remark")]
            public string Remark { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BankAccount> BankAccounts { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Transfer> Transfers { get; set; }

        }
    }
}
