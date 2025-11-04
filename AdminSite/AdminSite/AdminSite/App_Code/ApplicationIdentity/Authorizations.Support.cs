using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


    public partial class Authorizations
    {

        [ApplicableRole(Selectable = true, Description = "Admin_Support_ViewSpecialColumn")]
        public const string Admin_Support_ViewSpecialColumn = "Admin_Support_ViewSpecialColumn";

        [ApplicableRole(Selectable = true, Description = "Admin_Support_EditSpecialColumn")]
        public const string Admin_Support_EditSpecialColumn = "Admin_Support_EditSpecialColumn";


        [ApplicableRole(Selectable = true, Description = "Admin_Support_Supports_ViewEditDeleteErrorList")]
        public const string Admin_Support_Supports_ViewEditDeleteErrorList = "Admin_Support_Supports_ViewEditDeleteErrorList";

        [ApplicableRole(Selectable = true, Description = "Admin_Support_Supports_ViewModelsTablesPage")]
        public const string Admin_Support_Supports_ViewModelsTablesPage = "Admin_Support_Supports_ViewModelsTablesPage";



        [ApplicableRole(Selectable = true, Description = "Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentProvider")]
        public const string Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentProvider = "Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentProvider";

        [ApplicableRole(Selectable = true, Description = "Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentAccount")]
        public const string Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentAccount = "Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentAccount";


        [ApplicableRole(Selectable = true, Description = "Admin_Support_PaymentProviders_AccessPaymentProviderIntegration")]
        public const string Admin_Support_PaymentProviders_AccessPaymentProviderIntegration = "Admin_Support_PaymentProviders_AccessPaymentProviderIntegration";



        [ApplicableRole(Selectable = true, Description = "Admin_Support_Vendors_ViewCreateEditDeleteVendor")]
        public const string Admin_Support_Vendors_ViewCreateEditDeleteVendor = "Admin_Support_Vendors_ViewCreateEditDeleteVendor";

        [ApplicableRole(Selectable = true, Description = "Admin_Support_Vendors_AccessVendorIntegration")]
        public const string Admin_Support_Vendors_AccessVendorIntegration = "Admin_Support_Vendors_AccessVendorIntegration";


        [ApplicableRole(Selectable = true, Description = "Admin_Support_Vendors_AddEditDeleteAccount")]
        public const string Admin_Support_Vendors_AddEditDeleteAccount = "Admin_Support_Vendors_AddEditDeleteAccount";



        [ApplicableRole(Selectable = true, Description = "Admin_Support_Settings_ViewSettings")]
        public const string Admin_Support_Settings_ViewSettings = "Admin_Support_Settings_ViewSettings";

        [ApplicableRole(Selectable = true, Description = "Admin_Support_Settings_ViewEditSettingTypes")]
        public const string Admin_Support_Settings_ViewEditSettingTypes = "Admin_Support_Settings_ViewEditSettingTypes";

        [ApplicableRole(Selectable = true, Description = "Admin_Support_Settings_ViewCreateEditDeleteSettingTypes")]
        public const string Admin_Support_Settings_ViewCreateEditDeleteSettingTypes = "Admin_Support_Settings_ViewCreateEditDeleteSettingTypes";



        [ApplicableRole(Selectable = true, Description = "Admin_Support_Site_Template_ViewCreateEditDeleteTemplate")]
        public const string Admin_Support_Site_Template_ViewCreateEditDeleteTemplate = "Admin_Support_Site_Template_ViewCreateEditDeleteTemplate";


        [ApplicableRole(Selectable = true, Description = "Admin_Support_Site_ViewCreateEditDeleteSite")]
        public const string Admin_Support_Site_ViewCreateEditDeleteSite = "Admin_Support_Site_ViewCreateEditDeleteSite";

        [ApplicableRole(Selectable = true, Description = "Admin_Support_Site_SiteDomain_ViewCreateEditDeleteSiteDomain")]
        public const string Admin_Support_Site_SiteDomain_ViewCreateEditDeleteSiteDomain = "Admin_Support_Site_SiteDomain_ViewCreateEditDeleteSiteDomain";


        //[ApplicableRole(Selectable = true, Description = "Admin_Site_EditSettings")]
        //public const string Admin_Site_EditSettings = "Admin_Site_EditSettings";


        //[ApplicableRole(Selectable = true, Description = "Admin_Site_EditSettings")]
        //public const string Admin_Site_EditPaymentAccountOption = "Admin_Site_EditPaymentAccountOption";



    }


