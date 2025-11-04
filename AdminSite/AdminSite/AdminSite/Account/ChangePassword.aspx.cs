using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Account_ChangePassword : PageBase
{
    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.IsPostBack) return;

        this.UserActionTracer.Trace(@"Accessing Change Password Page");
    }
    protected void ChangePassword_Click(object sender, EventArgs e)
    {
        if (IsValid)
        {
            ApplicationUserManager   manager = HttpContext.Current.GetApplicationUserManager();
            
            IdentityResult result = manager.ChangePassword(User.Identity.GetUserId(), CurrentPassword.Text, NewPassword.Text);

            if (result.Succeeded)
            {
                var user = manager.FindById(User.Identity.GetUserId());
                IdentityHelper.SignIn(manager, user, isPersistent: false);
                var successMessage = (this.GetLocalResourceObject("PasswordChangedSuccess") as string)??"Password has change successfully!";
                this.MessageSuccess(successMessage, "NextPage");

                this.UserActionTracer.Trace(@"Updated on Change Password Page", user.Id, "ApplicationIdentity", "AspNetUsers", "Update");
            }
            else
            {
                var failedMessage = (this.GetLocalResourceObject("PasswordChangedFailed") as string)??"Failed to change password!";
                this.MessageFail(failedMessage);
                //AddErrors(result);
            }
        }
    }

}