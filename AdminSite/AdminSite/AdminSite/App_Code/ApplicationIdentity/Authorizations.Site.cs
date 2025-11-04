using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


public partial class Authorizations
{

    //[ApplicableRole(Selectable = true, Description = "Admin_Site_ViewCreateEditDeleteTemplate")]
    //public const string Admin_Site_ViewCreateEditDeleteTemplate = "Admin_Site_ViewCreateEditDeleteTemplate";
    #region Template

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_Template_ViewEditTemplate")]
    public const string Admin_Site_SiteProperties_Template_ViewEditTemplate = "Admin_Site_SiteProperties_Template_ViewEditTemplate";


    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_Template_ViewTemplate")]
    public const string Admin_Site_SiteProperties_Template_ViewTemplate = "Admin_Site_SiteProperties_Template_ViewTemplate";

    #endregion

    #region SiteMessage

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_SiteMessage_ViewCreateEditDeleteSiteMessage")]
    public const string Admin_Site_SiteProperties_SiteMessage_ViewCreateEditDeleteSiteMessage = "Admin_Site_SiteProperties_SiteMessage_ViewCreateEditDeleteSiteMessage";


    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_SiteMessage_ViewSiteMessage")]
    public const string Admin_Site_SiteProperties_SiteMessage_ViewSiteMessage = "Admin_Site_SiteProperties_SiteMessage_ViewSiteMessage";

    #endregion

    #region Tag

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_Tag_ViewCreateEditDeleteTag")]
    public const string Admin_Site_SiteProperties_Tag_ViewCreateEditDeleteTag = "Admin_Site_SiteProperties_Tag_ViewCreateEditDeleteTag";

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_Tag_ViewTag")]
    public const string Admin_Site_SiteProperties_Tag_ViewTag = "Admin_Site_SiteProperties_Tag_ViewTag";

    #endregion

    #region PaymentFundOutAmountChecking

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewCreateEditDeletePaymentFundOutAmountChecking")]
    public const string Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewCreateEditDeletePaymentFundOutAmountChecking = "Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewCreateEditDeletePaymentFundOutAmountChecking";

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewPaymentFundOutAmountChecking")]
    public const string Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewPaymentFundOutAmountChecking = "Admin_Site_SiteProperties_PaymentFundOutAmountChecking_ViewPaymentFundOutAmountChecking";

    #endregion


    #region SitePaymentAccountOption

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_SitePaymentAccountOption_ViewCreateEditDeleteSitePaymentAccountOption")]
    public const string Admin_Site_SiteProperties_SitePaymentAccountOption_ViewCreateEditDeleteSitePaymentAccountOption = "Admin_Site_SiteProperties_SitePaymentAccountOption_ViewCreateEditDeleteSitePaymentAccountOption";

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_SitePaymentAccountOption_ViewSitePaymentAccountOption")]
    public const string Admin_Site_SiteProperties_SitePaymentAccountOption_ViewSitePaymentAccountOption = "Admin_Site_SiteProperties_SitePaymentAccountOption_ViewSitePaymentAccountOption";

    #endregion


    #region SiteDomain

    [ApplicableRole(Selectable = true, Description = "Admin_Site_SiteProperties_SiteDomain_ViewSiteDomain")]
    public const string Admin_Site_SiteProperties_SiteDomain_ViewSiteDomain = "Admin_Site_SiteProperties_SiteDomain_ViewSiteDomain";

    #endregion

    [ApplicableRole(Selectable = true, Description = "Admin_Site_ViewEditSite")]
    public const string Admin_Site_ViewEditSite = "Admin_Site_ViewEditSite";



}