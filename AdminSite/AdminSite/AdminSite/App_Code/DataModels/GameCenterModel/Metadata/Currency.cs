namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.Helpers;
    using IConnectix.CommonLibrary.Extensions;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;


    [LocalizeDisplayName(ResourceType = typeof(Resources.CurrencyResource), Name = "Currency")]
    [MetadataType(typeof(Metadata.MetaCurrency))]
    [AllowDelete(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowInsert(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes)]
    [AllowUpdate(Authorizations.Admin_Support_Settings_ViewCreateEditDeleteSettingTypes, Authorizations.Admin_Support_Settings_ViewEditSettingTypes)]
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
            [Display(Order=100, ResourceType=typeof(Resources.CurrencyResource), Name="Code")]
            public string Code { get; set; }



            [Display(Order = 400, ResourceType = typeof(Resources.CurrencyResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }


            [FilterUIHint("Contains")]
            [Display(Order = 200, ResourceType = typeof(Resources.CurrencyResource), Name = "Name")]
            public string Name { get; set; }


            [FilterUIHint("Contains")]
            [Display(Order = 300, ResourceType = typeof(Resources.CurrencyResource), Name = "Names")]
            [UIHint("Names")]
            public string Names { get; set; }



            [ScaffoldColumn(false)]
            [UIHint("ManyToMany", null, UIHintParams.RepeatColumns, 1)]
            public virtual ICollection<Bank> Banks { get; set; }
            


            [ScaffoldColumn(false)]
            public virtual ICollection<Adjustment> Adjustments { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBalanceTransaction> MemberBalanceTransactions { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBankAccount> MemberBankAccounts { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberTransfer> MemberTransfers { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Payment> Payments { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountBankCurrency> PaymentAccountBankCurrencies { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountFee> PaymentAccountFees { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<VendorAccountCurrent> VendorAccountCurrents { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<VendorAccountTransfer> VendorAccountTransfers { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Site> Sites { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Rebate> Rebates { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryMemberDailySummary> BetHistoryMemberDailySummaries { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistorySiteDailySummary> BetHistorySiteDailySummaries { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBalance> MemberBalances { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<SiteDepositDailySummary> SiteDepositDailySummaries { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<SiteWithdrawDailySummary> SiteWithdrawDailySummaries { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<SitePaymentAccountOption> SitePaymentAccountOptions { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccount> PaymentAccounts { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountFundInDailySummary> PaymentAccountFundInDailySummaries { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccountFundOutDailySummary> PaymentAccountFundOutDailySummaries { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistory> BetHistories { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryVendorAccountDailySummary> BetHistoryVendorAccountDailySummaries { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentFundOutAmountChecking> PaymentFundOutAmountCheckings { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Deposit> Deposits { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<DepositBankAccount> DepositBankAccounts { get; set; }



        }
    }

}