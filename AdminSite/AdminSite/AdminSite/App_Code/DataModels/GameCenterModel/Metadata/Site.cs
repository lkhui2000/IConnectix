namespace DataModels.GameCenterModel
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;

    using IConnectix.CommonLibrary.DataAnnotations;
    using System.Web.UI.WebControls;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using IConnectix.CommonLibrary.DynamicData.DataAnnotations;
    using System.Linq;
    using DynamicData;



    [MetadataType(typeof(Metadata.MetaSite))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.SiteResource), Name = "Site")]
    [AllowInsert(Authorizations.Admin_Support_Site_ViewCreateEditDeleteSite)]
    [AllowUpdate(Authorizations.Admin_Support_Site_ViewCreateEditDeleteSite, Authorizations.Admin_Site_ViewEditSite)]
    [AllowDelete(Authorizations.Admin_Support_Site_ViewCreateEditDeleteSite)]
    public partial class Site : IAuditable
    {
        public override string ToString()
        {
            return this.Name;
        }

    }

    namespace Metadata
    {
        [EntityUIHint("Tabs")]
        public abstract class MetaSite
        {

            #region Properties

            [MyRequired]
            [Display(Order = 10, ResourceType = typeof(Resources.SiteResource), Name = "Name")]
            public string Name { get; set; }


            [MyRequired]
            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [RegularExpression(@".*\{account\}.*", ErrorMessageResourceType = typeof(Resources.SiteResource), ErrorMessageResourceName = "Validation_Account")]
            [Display(Order = 50, ResourceType = typeof(Resources.SiteResource), Name = "GameVendorAccessURLFormat")]
            public string GameVendorAccessURLFormat { get; set; }



            [MyRequired]
            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [RegularExpression(@".*\{UID\}.*", ErrorMessageResourceType = typeof(Resources.SiteResource), ErrorMessageResourceName = "Validation_UID")]
            [Display(Order = 100, ResourceType = typeof(Resources.SiteResource), Name = "FundOutFrontURLFormat")]
            public string FundOutFrontURLFormat { get; set; }




            [MyRequired]
            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [RegularExpression(@".*\{UID\}.*", ErrorMessageResourceType = typeof(Resources.SiteResource), ErrorMessageResourceName = "Validation_UID")]
            [Display(Order = 150, ResourceType = typeof(Resources.SiteResource), Name = "FundOutBackURLFormat")]
            public string FundOutBackURLFormat { get; set; }


            [MyRequired]
            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [RegularExpression(@".*\{UID\}.*", ErrorMessageResourceType = typeof(Resources.SiteResource), ErrorMessageResourceName = "Validation_UID")]
            [Display(Order = 200, ResourceType = typeof(Resources.SiteResource), Name = "FundInFrontURLFormat")]
            public string FundInFrontURLFormat { get; set; }


            [MyRequired]
            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [RegularExpression(@".*\{UID\}.*", ErrorMessageResourceType = typeof(Resources.SiteResource), ErrorMessageResourceName = "Validation_UID")]
            [Display(Order = 250, ResourceType = typeof(Resources.SiteResource), Name = "FundInBackURLFormat")]
            public string FundInBackURLFormat { get; set; }


            [ScaffoldColumnFor(Authorizations.Admin_Support_ViewSpecialColumn)]
            [Display(Order = 300, ResourceType = typeof(Resources.SiteResource), Name = "UsingSSL")]
            public Nullable<bool> UsingSSL { get; set; }





            [MyRequiredSelect]
            [UIHint("ForeignKey")]
            [Display(Order = 400, ResourceType = typeof(Resources.SiteResource), Name = "Timezone")]
            public virtual Timezone Timezone { get; set; }
            public Nullable<int> TimezoneOffset { get; set; }







            [UIHint("ManyToManyFullList")]
            [Display(Order = 600, ResourceType = typeof(Resources.SiteResource), Name = "Currencies")]
            public virtual ICollection<Currency> Currencies { get; set; }


            [AllowNavigation(true)]
            [UIHint("ManyToMany", null
                , UIHintParams.RepeatDirection, RepeatDirection.Vertical
                , UIHintParams.RepeatColumns, 1
                , UIHintParams.GroupInOverlay, true
                )]
            [Display(Order = 700, ResourceType = typeof(Resources.SiteResource), Name = "PaymentAccounts")]
            public virtual ICollection<PaymentAccount> PaymentAccounts { get; set; }


            [UIHint("ManyToMany", null
                , UIHintParams.RepeatDirection, RepeatDirection.Vertical
                , UIHintParams.RepeatColumns, 1
                , UIHintParams.GroupInOverlay, true
                , UIHintParams.ManyToManyPopulationType, typeof(MetaSite)
                , UIHintParams.ManyToManyPopulationFunctionName, "ManyToManyPopulation_VendorAccount"
                , UIHintParams.ManyToManyReadOnlyPopulationType, typeof(MetaSite)
                , UIHintParams.ManyToManyReadOnlyPopulationFunctionName, "ManyToManyReadOnlyPopulation_VendorAccount"
                )]
            [Display(Order = 800, ResourceType = typeof(Resources.SiteResource), Name = "VendorAccounts")]
            public virtual ICollection<VendorAccount> VendorAccounts { get; set; }




            [UIHint("ReferChildren", null
                , UIHintParams.ReferChildrenChildrenColumnName, "Members"
                )]
            [DisplayFormat(DataFormatString = "{0:N0}")]
            [Display(Order = 900, ResourceType = typeof(Resources.SiteResource), Name = "TotalMember")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<long> TotalMember { get; set; }




            [UIHint("ReferChildren", null
                , UIHintParams.ReferChildrenChildrenColumnName, "Members"
                , UIHintParams.ReferChildrenAdditionalQueryString, "Active=true"
                )]
            [DisplayFormat(DataFormatString = "{0:N0}")]
            [Display(Order = 1000, ResourceType = typeof(Resources.SiteResource), Name = "TotalActive")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<long> TotalActive { get; set; }


            [UIHint("ReferChildren", null
                , UIHintParams.ReferChildrenChildrenColumnName, "Members"
                , UIHintParams.ReferChildrenAdditionalQueryString, "Locked=true"
                )]
            [DisplayFormat(DataFormatString = "{0:N0}")]
            [Display(Order = 1100, ResourceType = typeof(Resources.SiteResource), Name = "TotalLocked")]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            public Nullable<long> TotalLocked { get; set; }




            [EntityTemplate("List")]
            [ShowColumnOnlyIn(PageTemplate.Details)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "IsDraft, Title, Details, Language, PublishDate, ExpiryDate, Tags, CreatedDate, CreatedBy"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewPageSizes, "10, 20, 50"
                , UIHintParams.GridViewFilters, "Title, Details, Language, CreatedDate"
                , UIHintParams.GridViewShowInsert, true
                )]
            [ScaffoldColumnFor(Authorizations.Admin_Site_SiteProperties_SiteMessage_ViewCreateEditDeleteSiteMessage, Authorizations.Admin_Site_SiteProperties_SiteMessage_ViewSiteMessage)]
            [Display(Order = 1115, ResourceType = typeof(Resources.SiteResource), Name = "SiteMessages")]
            public virtual ICollection<SiteMessage> SiteMessages { get; set; }



            [EntityTemplate("List")]
            [ShowColumnOnlyIn(PageTemplate.Details | PageTemplate.List)]
            //[UIHint("ListChildren", null
            //    , "AllowNavigation", true
            //    , UIHintParams.ShowInsertChildren, true
            //    , UIHintParams.GroupInOverlay, true
            //    )]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "Domain, ExpiryDate, Remarks"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewShowInsert, true
                , UIHintParams.GridViewFilters, "Domain, Remarks, ExpiryDate"
                )]
            [Display(Order = 1130, ResourceType = typeof(Resources.SiteResource), Name = "SiteDomains")]
            [ScaffoldColumnFor(Authorizations.Admin_Site_SiteProperties_SiteDomain_ViewSiteDomain)]
            public virtual ICollection<SiteDomain> SiteDomains { get; set; }




            [EntityTemplate("List")]
            [ShowColumnOnlyIn(PageTemplate.Details | PageTemplate.List)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "Name, Names, SitePaymentAccountOptions, ExemptedPaymentFundOutAmountCheckings, CreatedDate, CreatedBy"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewShowInsert, true
                , UIHintParams.GridViewFilters, "Name, Names"
                )]
            [ScaffoldColumnFor(Authorizations.Admin_Site_SiteProperties_Tag_ViewCreateEditDeleteTag, Authorizations.Admin_Site_SiteProperties_Tag_ViewTag)]
            [Display(Order = 1150, ResourceType = typeof(Resources.SiteResource), Name = "Tags")]
            public virtual ICollection<Tag> Tags { get; set; }




            [EntityTemplate("List")]
            [ShowColumnOnlyIn(PageTemplate.Details | PageTemplate.List)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "Active, IsDefault, Name, PaymentAccount, Currency, PaymentType, AmountMin, AmountMax, Tags"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewShowInsert, true
                , UIHintParams.GridViewFilters, "Name, PaymentAccount, PaymentType, Active, IsDefault"
                )]
            [Display(Order = 1200, ResourceType = typeof(Resources.SiteResource), Name = "SitePaymentAccountOptions")]
            [ScaffoldColumnFor(Authorizations.Admin_Site_SiteProperties_SitePaymentAccountOption_ViewCreateEditDeleteSitePaymentAccountOption, Authorizations.Admin_Site_SiteProperties_SitePaymentAccountOption_ViewSitePaymentAccountOption)]
            public virtual ICollection<SitePaymentAccountOption> SitePaymentAccountOptions { get; set; }




            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "Name, PaymentAccount, Currency, AmountMin, AmountMax, ExemptedTags"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewPageSizes, "10, 20, 50"
                , UIHintParams.GridViewFilters, "Name, Bank, Currency"
                , UIHintParams.GridViewShowInsert, true
                )]
            [Display(Order = 1250, ResourceType = typeof(Resources.SiteResource), Name = "PaymentFundOutAmountCheckings")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [ScaffoldColumnFor(Authorizations.Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewCreateEditDeletePaymentFundOutAmountChecking, Authorizations.Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewPaymentFundOutAmountChecking)]
            public virtual ICollection<PaymentFundOutAmountChecking> PaymentFundOutAmountCheckings { get; set; }





            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "Name, TemplateType, Subjects, CreatedDate, UpdatedDate, UpdatedBy"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewPageSizes, "10, 20, 50"
                , UIHintParams.GridViewFilters, "Name, Subjects"
                , UIHintParams.GridViewShowInsert, true
                )]
            [ScaffoldColumnFor(Authorizations.Admin_Site_SiteProperties_Template_ViewEditTemplate, Authorizations.Admin_Site_SiteProperties_Template_ViewTemplate)]
            [Display(Order = 1255, ResourceType = typeof(Resources.SiteResource), Name = "Templates")]
            public virtual ICollection<Template> Templates { get; set; }





            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "TransactionDate, VendorAccount, Currency, BetAmount, WonLoss, Pending, EligibleStakes, TotalRecord"
                , UIHintParams.GridViewShowActionColumns, false
                , UIHintParams.GridViewPageSizes, "10, 20, 50"
                , UIHintParams.GridViewFilters, "Currency, VendorAccount, TransactionDate"
                )]

            [Display(Order = 1300, ResourceType = typeof(Resources.SiteResource), Name = "BetHistorySiteDailySummaries")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            public virtual ICollection<BetHistorySiteDailySummary> BetHistorySiteDailySummaries { get; set; }




            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "TransactionDate, PaymentAccount, Currency, TotalAmount, TotalFee, TotalRecord"
                , UIHintParams.GridViewShowActionColumns, false
                , UIHintParams.GridViewPageSizes, "10, 20, 50"
                , UIHintParams.GridViewFilters, "Currency, TransactionDate, PaymentAccount"
                )]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 1400, ResourceType = typeof(Resources.SiteResource), Name = "SiteDepositDailySummaries")]
            public virtual ICollection<SiteDepositDailySummary> SiteDepositDailySummaries { get; set; }





            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "TransactionDate, PaymentAccount, Currency, TotalAmount, TotalFee, TotalRecord"
                , UIHintParams.GridViewShowActionColumns, false
                , UIHintParams.GridViewPageSizes, "10, 20, 50"
                , UIHintParams.GridViewFilters, "TransactionDate, PaymentAccount, Currency"
                )]

            [Display(Order = 1500, ResourceType = typeof(Resources.SiteResource), Name = "SiteWithdrawDailySummaries")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            public virtual ICollection<SiteWithdrawDailySummary> SiteWithdrawDailySummaries { get; set; }






            [FilterUIHint("DateRange", null)]
            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 600000000, ResourceType = typeof(Resources.SiteResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }





            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 700000000, ResourceType = typeof(Resources.SiteResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }





            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 800000000, ResourceType = typeof(Resources.SiteResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }





            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 900000000, ResourceType = typeof(Resources.SiteResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }





            [ScaffoldColumn(false)]
            public virtual ICollection<FundInPayment> FundInPayments { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<FundOutPayment> FundOutPayments { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentFundOutBankAccount> PaymentFundOutBankAccounts { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Adjustment> Adjustments { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<Member> Members { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBalanceTransaction> MemberBalanceTransactions { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberTransfer> MemberTransfers { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Rebate> Rebates { get; set; }


            //[ScaffoldColumn(false)]
            //public virtual ICollection<Payment> Payments { get; set; }



            [ScaffoldColumn(false)]
            public string GameVendorAnonmyousURLFormat { get; set; }


            [ScaffoldColumn(false)]
            public string GameVendorMemberURLFormat { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistoryMemberDailySummary> BetHistoryMemberDailySummaries { get; set; }




            [ScaffoldColumn(false)]
            public virtual ICollection<MemberBalance> MemberBalances { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<BetHistory> BetHistories { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<MemberMessage> MemberMessages { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Deposit> Deposits { get; set; }



            #endregion

            #region ManyToManyPopulation functions

            public static IQueryable<VendorAccount> ManyToManyPopulation_VendorAccount(IQueryable<VendorAccount> query, IEnumerable<VendorAccount> accounts, List<IObservable> subjects)
            {
                var filtered = query;

                filtered = filtered.Where(x => x.VendorCode != "HOST");

                return filtered;
            }

            public static IEnumerable<VendorAccount> ManyToManyReadOnlyPopulation_VendorAccount(IEnumerable<VendorAccount> list)
            {
                return list.Where(x => x.VendorCode != "HOST");
            }

            #endregion
        }
    }

}