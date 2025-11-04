namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using NotAClue.ComponentModel.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;


    [MetadataType(typeof(Metadata.MetaPaymentAccount))]
    [LocalizeDisplayName(Name = "PaymentAccount", ResourceType=typeof(Resources.PaymentAccountResource))]
    [AllowDelete(Authorizations.Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentAccount)]
    [AllowUpdate(Authorizations.Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentAccount)]
    [AllowInsert(Authorizations.Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentAccount)]
    public partial class PaymentAccount : IAuditable
    {
        public override string ToString()
        {

            return string.Format("({0}) {1}", this.PaymentProvider, this.Name);
        }
    }


    namespace Metadata
    {

        [EntityUIHint("Tabs")]
        public partial class MetaPaymentAccount
        {

            [ScaffoldColumn(false)]
            public int ID { get; set; }



            
            [Display(Order = 100000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "Name")]
            public string Name { get; set; }



            
            [Display(Order = 150000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "PaymentProvider")]
            public virtual PaymentProvider PaymentProvider { get; set; }
            public string PaymentProviderCode { get; set; }




            [Display(Order = 200000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }




            [Display(Order = 300000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "SupportFundIn")]
            public Nullable<bool> SupportFundIn { get; set; }




            [Display(Order = 400000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "SupportFundOut")]
            public Nullable<bool> SupportFundOut { get; set; }



            [ScaffoldColumn(false)]
            [Display(Order = 500000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "Payments")]
            public virtual ICollection<Payment> Payments { get; set; }




            [Display(Order = 700000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "Timezone")]
            public virtual Timezone Timezone { get; set; }
            public Nullable<int> TimezoneOffset { get; set; }



            
            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewShowInsert, true
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewDisplayColumns, "Active, Currency, Bank, FeeType, FeeRate, FeeAmount, AmountMin, AmountMax"
                , UIHintParams.GridViewFilters, "Active, Currency, Fee"
                )]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 800000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "PaymentAccountFees")]
            public virtual ICollection<PaymentAccountFee> PaymentAccountFees { get; set; }




            
            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewShowInsert, true
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewDisplayColumns, "ID, PaymentStatus, Site, TransactionDate, Member, Currency, Bank, Amount, Fee"
                , UIHintParams.GridViewFilters, "ID, Currency, PaymentStatus, Site, Currency, Bank, TransactionDate"
                )]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 830000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "FundInPayments")]
            public virtual ICollection<FundInPayment> FundInPayments { get; set; }





            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewShowInsert, true
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewDisplayColumns, "ID, PaymentStatus, Site, TransactionDate, Member, Currency, MemberBankAccount, Amount, Fee"
                , UIHintParams.GridViewFilters, "ID, Currency, PaymentStatus, Site, Currency, Bank, TransactionDate"
                )]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 830000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "FundOutPayments")]
            public virtual ICollection<FundOutPayment> FundOutPayments { get; set; }





            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewShowInsert, true
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewDisplayColumns, "TransactionDate, Currency, TotalDoneAmount, TotalDoneFee, TotalDoneRecord, TotalApprovedAmount, , TotalApprovedFee, TotalApprovedRecord, TotalRejectedRecord, TotalPendingRecord, TotalFailedRecord, TotalCanceledRecord"
                , UIHintParams.GridViewFilters, "TransactionDate, Currency"
                )]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 840000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "PaymentAccountFundInDailySummaries")]
            public virtual ICollection<PaymentAccountFundInDailySummary> PaymentAccountFundInDailySummaries { get; set; }






            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewShowInsert, true
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewDisplayColumns, "TransactionDate, Currency, TotalDoneAmount, TotalDoneFee, TotalDoneRecord, TotalApprovedAmount, , TotalApprovedFee, TotalApprovedRecord, TotalRejectedRecord, TotalPendingRecord, TotalFailedRecord, TotalCanceledRecord"
                , UIHintParams.GridViewFilters, "TransactionDate, Currency"
                )]
            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 850000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "PaymentAccountFundOutDailySummaries")]
            public virtual ICollection<PaymentAccountFundOutDailySummary> PaymentAccountFundOutDailySummaries { get; set; }





            [Display(Order = 900000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "Sites")]
            public virtual ICollection<Site> Sites { get; set; }






            [Display(Order = 1000000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "PaymentAccountBankCurrencies")]
            [UIHint("ListChildren", null,
                UIHintParams.ShowInsertChildren, false)]
            public virtual ICollection<PaymentAccountBankCurrency> PaymentAccountBankCurrencies { get; set; }




            [Display(Order = 1000000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "Currencies")]
            public virtual ICollection<Currency> Currencies { get; set; }



            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 1100000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }



            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 1200000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }



            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 1300000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }



            [HideColumnIn(PageTemplate.Insert | PageTemplate.Edit | PageTemplate.List)]
            [Display(Order = 1400000, ResourceType = typeof(Resources.PaymentAccountResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }




            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentFundOutAmountChecking> PaymentFundOutAmountCheckings { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<SiteDepositDailySummary> SiteDepositDailySummaries { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<SiteWithdrawDailySummary> SiteWithdrawDailySummaries { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<SitePaymentAccountOption> SitePaymentAccountOptions { get; set; }
        }
    }
}