using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;

namespace IConnectix.Application.Identity
{
    [Export(typeof(IApplicationIdentityContext))]
    public class DefaultApplicationIdentityContext : IApplicationIdentityContext
    {
        public ApplicationUser GetCurrenctApplicationUser()
        {
            var manager = this.GetApplicationUserManager();
            var user = manager.FindById(HttpContext.Current.User.Identity.GetUserId());
            return user;
        }

        public ApplicationUserManager GetApplicationUserManager()
        {
            return HttpContext.Current.GetApplicationUserManager();
        }

        public ApplicationRoleManager GetApplicationRoleManager()
        {
            return HttpContext.Current.GetApplicationRoleManager();
        }
    }
}
