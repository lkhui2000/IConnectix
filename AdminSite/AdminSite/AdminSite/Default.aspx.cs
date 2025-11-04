using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using Microsoft.AspNet.Identity;
using IConnectix.Application.Identity;
using System.Dynamic;
using System.Threading.Tasks;
using IConnectix.CommonLibrary.Logging;
using System.ComponentModel.Composition;

public partial class _Default : PageBase
{
    protected async void Page_Load(object sender, EventArgs e)
    {

        ////new System.Web.Security.AuthorizationStoreRoleProvider().

        //var rm = HttpContext.Current.GetApplicationUserManager();
        //var user = this.GetCurrentUser();
        ////rm.AddToRole(user.Id, AdminAuthorizations.Admin);

        //var manager = HttpContext.Current.GetApplicationUserManager();
        //var user1 = new ApplicationUser() { UserName = "Admin", ApplicationName = Global.ApplicationName, Active = true, Email = "lkhui2000@gmail.com", PhoneNumber = "0123333333" };
        //IdentityResult result = manager.Create(user1, "asdf1234");

        //LogManager.Instance.Logger.LogError(new Exception("Simply test"), "haiz");

        //this.Label1.Text = this.Haiz.Count().ToString();

        //this.Haiz.ToList().ForEach(x => this.Label1.Text += x.Value.Invoke());

        //HttpContext.Current.GetCurrentUser().IsUserInRoles()

        //ApplicationUserManager um = this.GetApplicationUserManager();
        //ApplicationRoleManager rm = this.GetApplicationRoleManager();
        //ApplicationCharacterManager cm = this.GetApplicationCharacterManager();
        //var c = new Character() { Name = "ironman10" };
        //c.IdentityRoles.Add(rm.Roles.First());
        //var rr = await  cm.CreateAsync(c);
        

        //var ccc = cm.FindByName("ironman10");

        //ccc.IdentityRoles.Add(rm.Roles.ToList()[2]);
        //ccc.IdentityRoles.Add(rm.Roles.ToList()[6]);
        //ccc.IdentityRoles.Add(rm.Roles.ToList()[5]);
        //ccc.IdentityRoles.Remove(ccc.IdentityRoles.First());
            
        //await cm.UpdateAsync(ccc);       
        

    }


}