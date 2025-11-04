using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    
    public partial class Authorizations
    {

        [ApplicableRole(Selectable = true, Description = "Admin_Site_FundInPayment_ViewFundInPayment")]
        public const string Admin_Site_FundInPayment_ViewFundInPayment = "Admin_Site_FundInPayment_ViewFundInPayment";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_FundInPayment_ApproveRejectFundInPayment")]
        public const string Admin_Site_FundInPayment_ApproveRejectFundInPayment = "Admin_Site_FundInPayment_ApproveRejectFundInPayment";


        [ApplicableRole(Selectable = true, Description = "Admin_Site_FundInPayment_AfterApproveRejectFundInPayment")]
        public const string Admin_Site_FundInPayment_AfterApproveRejectFundInPayment = "Admin_Site_FundInPayment_AfterApproveRejectFundInPayment";





        [ApplicableRole(Selectable = true, Description = "Admin_Site_FundOutPayment_ViewFundOutPayment")]
        public const string Admin_Site_FundOutPayment_ViewFundOutPayment = "Admin_Site_FundOutPayment_ViewFundOutPayment";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_FundOutPayment_ApproveRejectFundOutPayment")]
        public const string Admin_Site_FundOutPayment_ApproveRejectFundOutPayment = "Admin_Site_FundOutPayment_ApproveRejectFundOutPayment";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_FundOutPayment_AfterApproveRejectFundOutPayment")]
        public const string Admin_Site_FundOutPayment_AfterApproveRejectFundOutPayment = "Admin_Site_FundOutPayment_AfterApproveRejectFundOutPayment";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_FundOutPayment_FundOutBankAccount_ViewCreateEditFundOutBankAccounts")]
        public const string Admin_Site_FundOutPayment_FundOutBankAccount_ViewCreateEditFundOutBankAccounts = "Admin_Site_FundOutPayment_FundOutBankAccount_ViewCreateEditFundOutBankAccounts";

        [ApplicableRole(Selectable = true, Description = "Admin_Site_FundOutPayment_FundOutBankAccount_ViewFundOutBankAccounts")]
        public const string Admin_Site_FundOutPayment_FundOutBankAccount_ViewFundOutBankAccounts = "Admin_Site_FundOutPayment_FundOutBankAccount_ViewFundOutBankAccounts";

    }


