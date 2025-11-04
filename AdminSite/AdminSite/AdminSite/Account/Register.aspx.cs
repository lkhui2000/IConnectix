using Microsoft.AspNet.Identity;
using System;
using System.Linq;
using System.Web.UI;
using System.Web;
using AdminSite;
using IConnectix.Application.Identity;

using Microsoft.AspNet.Identity.Owin;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Extensions;

public partial class Account_Register : PageBase
{
    protected void CreateUser_Click(object sender, EventArgs e)
    {
        //var manager = new ApplicationUserManager();
        var manager = this.Context.GetOwinContext().Get<ApplicationUserManager>();
        var user = new ApplicationUser() { UserName = UserName.Text, ApplicationName = Global.ApplicationName, Active = true };
        IdentityResult result = manager.Create(user, Password.Text);
        if (result.Succeeded)
        {
            IdentityHelper.SignIn(manager, user, isPersistent: false);
            IdentityHelper.RedirectToReturnUrl(Request.QueryString["ReturnUrl"], Response);
        }
        else
        {
            ErrorMessage.Text = result.Errors.FirstOrDefault();
        }
    }
}