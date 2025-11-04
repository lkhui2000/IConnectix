namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DataAnnotations;
    

    [MetadataType(typeof(Metadata.MetaBank))]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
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
            [Display(Order = 1000, ResourceType = typeof(Resources.BankResource), Name = "Code")]
            public string Code { get; set; }


            [FilterUIHint("Contains")]
            [Display(Order = 2000, ResourceType = typeof(Resources.BankResource), Name = "Name")]
            public string Name { get; set; }


            [FilterUIHint("Contains")]
            [UIHint("Names")]
            [Display(Order = 3000, ResourceType = typeof(Resources.BankResource), Name = "Names")]
            public string Names { get; set; }


            [Display(Order = 4000, ResourceType = typeof(Resources.BankResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }


            [FilterUIHint("Contains")]
            [ScaffoldColumn(false)]
            [Display(Order = 5000, ResourceType = typeof(Resources.BankResource), Name = "Remark")]
            public string Remark { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBankAccount> MemberBankAccounts { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Payment> Payments { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountBankCurrency> PaymentAccountBankCurrencies { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountFee> PaymentAccountFees { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Currency> Currencies { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentFundOutAmountChecking> PaymentFundOutAmountCheckings { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Deposit> Deposits { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<DepositBankAccount> DepositBankAccounts { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentFundOutBankAccount> PaymentFundOutBankAccounts { get; set; }

            
        }
    }
}
