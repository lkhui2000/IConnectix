using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using IConnectix.CommonLibrary.Extensions;


namespace IConnectix.GameCenter.Extensions
{
    public static class ControllerExtensions
    {
        private static IMemberManager GetMemberManager()
        {
            return DependencyResolver.Current.GetService<IMemberManager>();
        }

        private static ISiteCoordinator GetSiteCoordinator()
        {
            return DependencyResolver.Current.GetService<ISiteCoordinator>();
        }
        public static Member GetCurrentMember(this Controller controller)
        {

            var name = controller.HttpContext.User.Identity.Name;
            var manager = GetMemberManager();
            if (!string.IsNullOrEmpty(name) && manager!=null) 
                return manager.GetMember(name);
            return null;
        }

        public static Member GetCurrentMember(this ControllerBase controller)
        {
            var name = controller.ControllerContext.HttpContext.User.Identity.Name;
            var manager = GetMemberManager();
            if (!string.IsNullOrEmpty(name) && manager != null)
                return manager.GetMember(name);
            return null;
        }


        public static string GetCurrentMemberCode(this ControllerBase controller)
        {
            var name = controller.ControllerContext.HttpContext.User.Identity.Name;
            return name;
        }

        public static int? GetCurrentMemberID(this ControllerBase controller)
        {
            var name = controller.ControllerContext.HttpContext.User.Identity.Name;
            var siteCoordinator = GetSiteCoordinator();
            var siteName = siteCoordinator.GetCurrentSiteDomain();    

            Func<int?> f = new Func<int?>(() =>
            {
                var manager = GetMemberManager();
                if (!string.IsNullOrEmpty(name) && manager != null) {
                    var member = manager.GetMember(name);
                    return member.ID; 
                }
                return null;
            });
            return f.GetCache(siteName + name, TimeSpan.FromHours(12));
        }
    }
}
