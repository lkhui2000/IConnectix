using IConnectix.Application.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Microsoft.AspNet.Identity.Owin;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Extensions;
using System.Web.DynamicData;
using System.ComponentModel.Composition;

public partial class Account_CreateUser : System.Web.UI.Page
{
    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }


    private ApplicationUserManager userManager;

    protected void Page_Load(object sender, EventArgs e)
    {
        userManager = this.Context.GetOwinContext().Get<ApplicationUserManager>();


        if (!this.Page.IsPostBack)
            this.UserActionTracer.Trace(@"Accessing Create User Page");
    }

    protected string newUserID = "";
    protected void lnkInsert_Click(object sender, EventArgs e)
    {
        if (!this.IsValid) return;

        var userName = this.UserName.Text;
        var email = this.Email.Text;
        var phone = this.PhoneNumber.Text;
        var pwd = this.Password.Text;

        var manager = this.Context.GetOwinContext().Get<ApplicationUserManager>();
        var user = new ApplicationUser()
        {
            UserName = userName,
            Email = email,
            PhoneNumber = phone,
            Active = true,
            ApplicationName = Global.ApplicationName
        };
        var result = manager.Create(user, pwd);

        if (result.Succeeded){
            var nextPath = Global.MetaModels["ApplicationIdentity"].GetTable("AspNetUsers").GetActionPath(PageAction.Edit, new { Id = user.Id });
            this.MessageSuccess("User Create Successfully.", "function(){document.location='" + nextPath + "'}");

            this.UserActionTracer.Trace(@"Created on Create New User Page", user.Id, "ApplicationIdentity", "AspNetUsers", "Insert");
        }
        else {
            this.MessageError(String.Join("<br>", result.Errors.ToArray()));
        }
        
    }
    protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
    {
        var userName = args.Value;
        var user = userManager.FindByName(userName);
        args.IsValid = user == null;
    }




}