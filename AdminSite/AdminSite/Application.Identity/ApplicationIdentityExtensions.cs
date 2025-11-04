using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.AspNet.Identity;

namespace IConnectix.Application.Identity
{
    public static class ApplicationIdentiyExtensions
    {
        public static ApplicationUserManager GetApplicationUserManager(this HttpContext context)
        {
            return context.GetOwinContext().Get<ApplicationUserManager>();
        }

        public static ApplicationRoleManager GetApplicationRoleManager(this HttpContext context)
        {
            return context.GetOwinContext().Get<ApplicationRoleManager>();
        }

        public static ApplicationCharacterManager GetApplicationCharacterManager(this HttpContext context)
        {
            return context.GetOwinContext().Get<ApplicationCharacterManager>();
        }

        public static ApplicationUserManager GetApplicationUserManager(this Page page)
        {
            return HttpContext.Current.GetApplicationUserManager();
        }

        public static ApplicationRoleManager GetApplicationRoleManager(this Page page)
        {
            return HttpContext.Current.GetApplicationRoleManager();
        }

        public static ApplicationCharacterManager GetApplicationCharacterManager(this Page page)
        {
            return HttpContext.Current.GetApplicationCharacterManager();
        }

        public static bool IsUserInRoles(this ApplicationUser user, params string[] roles)
        {
            var rm = HttpContext.Current.GetApplicationUserManager();
            return roles.Any(x => rm.IsInRole(user.Id, x));
        }


    }

}
