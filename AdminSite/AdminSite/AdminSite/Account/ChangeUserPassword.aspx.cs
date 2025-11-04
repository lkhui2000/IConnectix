using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Account_ChangeUserPassword : PageBase
{

    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (this.IsPostBack) return;

        this.UserActionTracer.Trace(@"Accessing Changing User Password Page");
    }

    protected void ChangePassword_Click(object sender, EventArgs e)
    {
        if (IsValid)
        {
            ApplicationUserManager   manager = HttpContext.Current.GetApplicationUserManager();

            var user = manager.FindByName(UserName.Text);
            var token = manager.GeneratePasswordResetToken(user.Id);
            
            IdentityResult result = manager.ResetPassword(user.Id, token, NewPassword.Text);
            

            if (result.Succeeded)
            {
                var successMessage = (this.GetLocalResourceObject("PasswordChangedSuccess") as string) ?? "Password has change successfully!";
                this.MessageSuccess(successMessage, "NextPage");


                this.UserActionTracer.Trace(@"Updated on Changing User Password Page", user.Id, "ApplicationIdentity", "AspNetUsers", "Update");
            }
            else
            {
                var failedMessage = (this.GetLocalResourceObject("PasswordChangedFailed") as string) ?? "Failed to change password!";
                this.MessageFail(failedMessage);
            }
        }
    }


    protected void UserNameCustomValidator_ServerValidate(object source, ServerValidateEventArgs args)
    {
        ApplicationUserManager manager = HttpContext.Current.GetApplicationUserManager();
        var user = manager.FindByName(args.Value);
        args.IsValid = user != null;
    }
}