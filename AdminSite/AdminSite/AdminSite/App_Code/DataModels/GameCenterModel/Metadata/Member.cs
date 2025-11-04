namespace DataModels.GameCenterModel
{
    using IConnectix.CommonLibrary.DataAnnotations;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.ComponentModel.DataAnnotations;
    using NotAClue.ComponentModel.DataAnnotations;
    using IConnectix.CommonLibrary.DynamicData;
    using System.Linq;
    using DynamicData;
    using DataModels.ApplicationIdentityModel;
    using DataModels.MemberIdentityModel;

    [MetadataType(typeof(Metadata.MetaMember))]
    [LocalizeDisplayName(ResourceType = typeof(Resources.MemberResource), Name = "Member")]
    [AllowInsert(false)]
    [AllowDelete(false)]
    [AllowUpdate(Authorizations.Admin_Site_Member_EditMemberAffiliateCode, Authorizations.Admin_Site_Member_EditMemberEmail, Authorizations.Admin_Site_Member_EditMemberFields, Authorizations.Admin_Site_Member_EditMemberIsTester)]
    [AllowNavigation(Authorizations.Admin_Site_Member_ViewMember, Authorizations.Admin_Site_Member_EditMemberAffiliateCode, Authorizations.Admin_Site_Member_EditMemberEmail, Authorizations.Admin_Site_Member_EditMemberFields, Authorizations.Admin_Site_Member_EditMemberIsTester)]
    public partial class Member : IAuditable, IEntityUpdatable
    {
        public override string ToString()
        {
            return this.Code;
            //return string.Format("{1} ({0})", this.Site, this.Code);
        }

        //public virtual ICollection<FundInPayment> FundInPayments { get; set; }

        public static ValidationResult CheckMemberCodeExist(string code, ValidationContext context)
        {
            using (var c = new BackOfficeGameCenterDataContext())
            {
                return c.Members.Any(x => x.Code == code)
                    ? ValidationResult.Success
                    : new ValidationResult(Resources.MemberResource.Validation_MemberNotExist, new List<string>() { "Member" });
            }
        }


        public static IQueryable<MemberBalance> FilterHostMemberBalance(IQueryable<MemberBalance> query)
        {
            //return query.Where(x => x.VendorAccount.VendorCode != "HOST");
            return query.Where(x => x.VendorAccount.IsMemberTransferable ?? false);
        }



        public void Updating(object sender, EntityChangingEventArg args)
        {
            
        }

        public void Updated(object sender, EntityChangedEventArg args)
        {
            
            using (var icontext = new MemberIdentityDataContext())
            {
                var appMember = icontext.MemberUsers.Where(x => x.UserName == this.Code).FirstOrDefault();
                if (appMember != null) {
                    if (appMember.Email != this.Email) {
                        appMember.Email = this.Email;
                        icontext.SaveChanges();
                    }
                }
            }

        }
    }

    namespace Metadata
    {
        [EntityUIHint("Tabs")]
        [DisplayColumn("ID", "CreatedDate", true)]
        public partial class MetaMember
        {


            [Display(Order = 1000, ResourceType = typeof(Resources.MemberResource), Name = "ID")]
            public int ID { get; set; }


            [AllowUpdateColumn(false)]
            [Display(Order = 1500, ResourceType = typeof(Resources.MemberResource), Name = "Site")]
            public virtual Site Site { get; set; }
            public string SiteName { get; set; }




            [AllowUpdateColumn(false)]
            [FilterUIHint("Contains")]
            [Display(Order = 1700, ResourceType = typeof(Resources.MemberResource), Name = "Code")]
            public string Code { get; set; }




            [AllowUpdateColumn(false)]
            [Display(Order = 2000, ResourceType = typeof(Resources.MemberResource), Name = "Currency")]
            public virtual Currency Currency { get; set; }
            public string CurrencyCode { get; set; }







            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [Display(Order = 3000, ResourceType = typeof(Resources.MemberResource), Name = "FullName")]
            public string FullName { get; set; }









            [UIHint("Date")]
            [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7500, ResourceType = typeof(Resources.MemberResource), Name = "DOB")]
            public Nullable<System.DateTime> DOB { get; set; }





            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 7700, ResourceType = typeof(Resources.MemberResource), Name = "Gender")]
            public Nullable<bool> Gender { get; set; }





            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberEmail)]
            [FilterUIHint("Contains")]
            [Display(Order = 8000, ResourceType = typeof(Resources.MemberResource), Name = "Email")]
            public string Email { get; set; }



            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8100, ResourceType = typeof(Resources.MemberResource), Name = "EmailVerified", AutoGenerateFilter=false)]
            public Nullable<bool> EmailVerified { get; set; }



            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            //[HideColumnIn(PageTemplate.List)]
            [FilterUIHint("Contains")]
            [Display(Order = 8200, ResourceType = typeof(Resources.MemberResource), Name = "ContactNumber")]
            public string ContactNumber { get; set; }




            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8300, ResourceType = typeof(Resources.MemberResource), Name = "ContactNumberVerified")]
            public Nullable<bool> ContactNumberVerified { get; set; }


            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            //[HideColumnIn(PageTemplate.List)]
            [FilterUIHint("Contains")]
            [Display(Order = 8400, ResourceType = typeof(Resources.MemberResource), Name = "WeChat")]
            public string WeChat { get; set; }


            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 8500, ResourceType = typeof(Resources.MemberResource), Name = "WeChatVerified")]
            public Nullable<bool> WeChatVerified { get; set; }



            
            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 9000, ResourceType = typeof(Resources.MemberResource), Name = "Language", AutoGenerateFilter=false)]
            public virtual Language Language { get; set; }
            public string LanguageCode { get; set; }









            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 10000, ResourceType = typeof(Resources.MemberResource), Name = "Address")]
            public string Address { get; set; }



            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 11000, ResourceType = typeof(Resources.MemberResource), Name = "State")]
            public string State { get; set; }



            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [HideColumnIn(PageTemplate.List)]
            [FilterUIHint("ForeignKeyMultipleSelect")]
            [Display(Order = 12000, ResourceType = typeof(Resources.MemberResource), Name = "Nation", AutoGenerateFilter = false)]
            public virtual Nation Nation { get; set; }
            public string NationCode { get; set; }




            [AllowUpdateColumn(false)]
            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12050, ResourceType = typeof(Resources.MemberResource), Name = "NewRegisteredPromotionCode")]
            public string NewRegisteredPromotionCode { get; set; }



            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberAffiliateCode)]
            [FilterUIHint("Contains")]
            [Display(Order = 12050, ResourceType = typeof(Resources.MemberResource), Name = "AffiliateCode")]
            public string AffiliateCode { get; set; }


            [ScaffoldColumn(false)]
            public string Password { get; set; }



            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberFields)]
            [Display(Order = 12100, ResourceType = typeof(Resources.MemberResource), Name = "Active")]
            public Nullable<bool> Active { get; set; }



            [Display(Order = 12200, ResourceType = typeof(Resources.MemberResource), Name = "Locked")]
            public Nullable<bool> Locked { get; set; }


            [AllowUpdateColumn(Authorizations.Admin_Site_Member_EditMemberIsTester)]
            [Display(Order = 12210, ResourceType = typeof(Resources.MemberResource), Name = "IsTester")]
            public Nullable<bool> IsTester { get; set; }




            [HideColumnIn(PageTemplate.List)]
            [Display(Order = 12225, ResourceType = typeof(Resources.MemberResource), Name = "Tags")]
            public virtual ICollection<Tag> Tags { get; set; }




            //[HideColumnIn(PageTemplate.List | PageTemplate.Insert)]
            //[Display(Order = 12250, ResourceType = typeof(Resources.MemberResource), Name = "SitePaymentAccountOptions")]
            //public virtual ICollection<SitePaymentAccountOption> SitePaymentAccountOptions { get; set; }



            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "Remark, CreatedDate, CreatedBy, UpdatedDate, UpdatedBy"
                , UIHintParams.GridViewFilters, "Remark, CreatedDate"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewShowInsert, true
                )]

            [Display(Order = 12255, ResourceType = typeof(Resources.MemberResource), Name = "MemberRemarks")]
            public virtual ICollection<MemberRemark> MemberRemarks { get; set; }



            [ScaffoldColumn(false)]
            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, Title, Details, CreatedDate, CreatedBy"
                , UIHintParams.GridViewFilters, "Title, Details"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewShowInsert, true
                )]
            [Display(Order = 12255, ResourceType = typeof(Resources.MemberResource), Name = "MemberMessages")]
            public virtual ICollection<MemberMessage> MemberMessages { get; set; }





            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "VendorAccount, Currency, Amount"
                , UIHintParams.GridViewShowActionColumns, false
                , UIHintParams.GridViewPopulationFilterType, typeof(Member)
                , UIHintParams.GridViewPopulationFilterFunctionName, "FilterHostMemberBalance")]
            [Display(Order = 12500, ResourceType = typeof(Resources.MemberResource), Name = "MemberBalances")]
            public virtual ICollection<MemberBalance> MemberBalances { get; set; }








            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "VerifiedPassed, Disabled, Bank, Currency, AccountName, AccountNumber"
                , UIHintParams.GridViewFilters, "Bank, AccountName, AccountNumber"
                )]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [ScaffoldColumnFor(Authorizations.Admin_Site_Member_ViewMemberBankAccount)]
            [Display(Order = 12600, ResourceType = typeof(Resources.MemberResource), Name = "MemberBankAccounts")]
            public virtual ICollection<MemberBankAccount> MemberBankAccounts { get; set; }





            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, PaymentStatus, MemberBankAccount, PaymentAccount, Currency, Amount, Fee"
                , UIHintParams.GridViewFilters, "ID, PaymentStatus, PaymentAccount, Amount"
                )]
            [ScaffoldColumnFor(Authorizations.Admin_Site_FundInPayment_AfterApproveRejectFundInPayment, Authorizations.Admin_Site_FundInPayment_ApproveRejectFundInPayment, Authorizations.Admin_Site_FundInPayment_ViewFundInPayment)]
            [Display(Order = 13000, ResourceType = typeof(Resources.MemberResource), Name = "FundInPayments")]
            public virtual ICollection<FundInPayment> FundInPayments { get; set; }





            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, PaymentStatus, MemberBankAccount, PaymentAccount, Currency, Amount, Fee"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewFilters, "ID, PaymentStatus, PaymentAccount, Amount"
                )]
            [ScaffoldColumnFor(Authorizations.Admin_Site_FundOutPayment_AfterApproveRejectFundOutPayment
                , Authorizations.Admin_Site_FundOutPayment_FundOutBankAccount_ViewCreateEditFundOutBankAccounts
                , Authorizations.Admin_Site_FundOutPayment_FundOutBankAccount_ViewFundOutBankAccounts
                , Authorizations.Admin_Site_FundOutPayment_ViewFundOutPayment
                )]
            [Display(Order = 14000, ResourceType = typeof(Resources.MemberResource), Name = "FundOutPayments")]
            public virtual ICollection<FundOutPayment> FundOutPayments { get; set; }




            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, TransferStatus, VendorAccountFrom, VendorAccountTo, Currency, Amount, CreatedDate, CreatedBy"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewFilters, "ID, TransferStatus, VendorAccountFrom, VendorAccountTo, Amount, CreatedDate"
                )]
            [Display(Order = 15000, ResourceType = typeof(Resources.MemberResource), Name = "MemberTransfers")]
            [ScaffoldColumnFor(Authorizations.Admin_Site_MemberTransfer_ViewMemberTransfer)]
            public virtual ICollection<MemberTransfer> MemberTransfers { get; set; }




            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, AdjustmentStatus, Currency, Amount, CreatedDate, CreatedBy, UpdatedDate"
                , UIHintParams.GridViewFilters, "ID, AdjustmentStatus, Amount, CreatedDate"
                )]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 15500, ResourceType = typeof(Resources.MemberResource), Name = "Adjustments")]
            [ScaffoldColumnFor(Authorizations.Admin_Site_Adjustment_ApproveRejectAdjustment, Authorizations.Admin_Site_Adjustment_CreateAdjustment, Authorizations.Admin_Site_Adjustment_ViewAdjustment)]
            public virtual ICollection<Adjustment> Adjustments { get; set; }



            [ScaffoldColumn(false)]
            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, Status, Currency, RebateType, AmountGiven, CreatedDate, UpdatedDate, CreatedBy")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16200, ResourceType = typeof(Resources.MemberResource), Name = "Rebates")]
            [ScaffoldColumnFor(Authorizations.Admin_Site_Rebate_ViewCreateEditRebate, Authorizations.Admin_Site_Rebate_ViewRebate)]
            public virtual ICollection<Rebate> Rebates { get; set; }





            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, TransactionDate, VendorAccountDebit, VendorAccountCredit, Amount, RefTable, RefID, CreatedDate, CreatedBy"
                , UIHintParams.GridViewFilters, "ID, TransactionDate, RefTable, CreatedDate, VendorAccountDebit, VendorAccountCredit"
                )]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16400, ResourceType = typeof(Resources.MemberResource), Name = "MemberBalanceTransactions")]
            [ScaffoldColumnFor(Authorizations.Admin_Site_MemberBalanceTransaction_ViewMemberBalanceTransaction)]
            public virtual ICollection<MemberBalanceTransaction> MemberBalanceTransactions { get; set; }





            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "TransactionDate, VendorAccount, Currency, BetAmount, WonLoss, Pending, EligibleStakes, TotalRecord"
                , UIHintParams.GridViewFilters, "TransactionDate, VendorAccount, BetAmount, WonLoss, TotalRecord")]

            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16500, ResourceType = typeof(Resources.MemberResource), Name = "BetHistoryMemberDailySummaries")]
            public virtual ICollection<BetHistoryMemberDailySummary> BetHistoryMemberDailySummaries { get; set; }







            [EntityTemplate("List")]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, BetHistoryStatus, VendorAccount, RefID, BetAmount, WonLoss, TransactionDate"
                , UIHintParams.GridViewFilters, "BetHistoryStatus, VendorAccount, RefID, BetAmount, WonLoss, TransactionDate"
                )]
            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 16800, ResourceType = typeof(Resources.MemberResource), Name = "BetHistories")]
            [ScaffoldColumnFor(Authorizations.Admin_Site_BetHistory_ViewBetHistory)]
            public virtual ICollection<BetHistory> BetHistories { get; set; }



            [ScaffoldColumn(false)]
            //[Display(Order = 17100, ResourceType = typeof(Resources.MemberResource), Name = "BetHistories")]
            public virtual ICollection<IPRecord> IPRecords { get; set; }




            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Insert | PageTemplate.Edit)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "IP, IPAction, RecordCount"
                , UIHintParams.GridViewShowActionColumns, false
                , UIHintParams.GridViewFilters, "IP, IPAction, RecordCount"
                )]
            [Display(Order = 17300, ResourceType = typeof(Resources.MemberResource), Name = "IPRecordSummaries")]
            public virtual ICollection<IPRecordSummary> IPRecordSummaries { get; set; }



            [EntityTemplate("List")]
            [HideColumnIn(PageTemplate.List | PageTemplate.Insert | PageTemplate.Edit)]
            [UIHint("GridView", null
                , UIHintParams.GridViewDisplayColumns, "ID, Actions, IP, Duration, CreatedDate"
                , UIHintParams.GridViewShowActionColumns, true
                , UIHintParams.GridViewFilters, "ID, Actions, IP, CreatedDate"
                )]
            [Display(Order = 17300, ResourceType = typeof(Resources.MemberResource), Name = "MemberActionTraces")]
            [ScaffoldColumnFor(Authorizations.Admin_Site_Member_ViewMemberActionTrace)]
            public virtual ICollection<MemberActionTrace> MemberActionTraces { get; set; }



            [HideColumnIn(PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 17500, ResourceType = typeof(Resources.MemberResource), Name = "CreatedDate")]
            public Nullable<System.DateTime> CreatedDate { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 18000, ResourceType = typeof(Resources.MemberResource), Name = "CreatedBy")]
            public string CreatedBy { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 19000, ResourceType = typeof(Resources.MemberResource), Name = "UpdatedDate")]
            public Nullable<System.DateTime> UpdatedDate { get; set; }


            [HideColumnIn(PageTemplate.List | PageTemplate.Edit | PageTemplate.Insert)]
            [Display(Order = 20000, ResourceType = typeof(Resources.MemberResource), Name = "UpdatedBy")]
            public string UpdatedBy { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<IPMemberAccess> IPMemberAccesses { get; set; }



            [ScaffoldColumn(false)]
            public virtual ICollection<VendorAccountCurrent> VendorAccountCurrents { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<VendorAccountTransfer> VendorAccountTransfers { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<PaymentAccount> PaymentAccounts { get; set; }

            [ScaffoldColumn(false)]
            public virtual ICollection<VendorAccount> VendorAccounts { get; set; }


            [ScaffoldColumn(false)]
            public virtual ICollection<Deposit> Deposits { get; set; }


        }
    }
}
