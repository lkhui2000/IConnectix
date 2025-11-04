using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class UserControls_UserMenu : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.IsPostBack) return;

        this.lnkMyAccount.HRef = SiteURL.UserAccountURL;
        this.lnkChangePassword.HRef = SiteURL.UserChangePasswordURL;
    }

    protected void lsStatus_LoggingOut(object sender, LoginCancelEventArgs e)
    {
        Context.GetOwinContext().Authentication.SignOut();
    }




}