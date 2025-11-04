using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System;
using System.Web;
using System.Web.UI;
using AdminSite;
using IConnectix.Application.Identity;

public partial class Account_Login : PageBase
{
        protected void Page_Load(object sender, EventArgs e)
        {
            //OpenAuthLogin.ReturnUrl = Request.QueryString["ReturnUrl"];
            //var returnUrl = HttpUtility.UrlEncode(Request.QueryString["ReturnUrl"]);
        }

        protected void LogIn(object sender, EventArgs e)
        {
            if (IsValid)
            {
                
                //var manager = new ApplicationUserManager();
                //ApplicationUser user = manager.Find(UserName.Text, Password.Text);


                var manager = this.Context.GetApplicationUserManager();
                var user = manager.FindByName(UserName.Text);


                if (user != null)
                {
                    if (manager.SupportsUserLockout && manager.IsLockedOut(user.Id)) {

                        FailureText.Text = "user has been locked.";
                        ErrorMessage.Visible = true;
                        return;
                    }

                    if (manager.CheckPassword(user, Password.Text) && user.Active && user.ApplicationName == Global.ApplicationName)
                    {
                        if (manager.GetAccessFailedCount(user.Id) > 0)
                            manager.ResetAccessFailedCount(user.Id);

                        IdentityHelper.SignIn(manager, user, RememberMe.Checked);
                        IdentityHelper.RedirectToReturnUrl(Request.QueryString["ReturnUrl"], Response);
                        return;
                    }
                    else {
                        manager.AccessFailed(user.Id);
                    }
                }

                FailureText.Text = "Invalid username or password.";
                ErrorMessage.Visible = true;
            }
        }
}