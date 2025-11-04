using IConnectix.CommonLibrary.Helpers;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Routing;

namespace IConnectix.GameCenter.Vendors.MVC.Controllers
{

    public interface IVendorMaintainancePathRedirector 
    {
        RedirectToRouteResult GetMaintainaceResult(string vendorCode, string accountName);
    }

    public interface IVendorAnonmyousPageNotExistsRedirector
    {
        RedirectToRouteResult GetAnonmyousPageNotExistsResult(string vendorCode, string accountName);
    }

    public class GameVendorAccessController : LocalizeController
    {
        public IVendorMaintainancePathRedirector MaintainanceRedirector { get; set; }

        public IVendorAnonmyousPageNotExistsRedirector AnonmyousPageNotExistsRedirector { get; set; }

        public GameVendorAccessController(IVendorMaintainancePathRedirector p)
        {
            MaintainanceRedirector = p;
        }

        
        [HttpGet]
        public ActionResult Launch(VendorAccount account, Member member)
        {
            if (account == null || !(account.IsGameAccount ?? false)) return new HttpNotFoundResult();

            if (!(account.Active??false) && this.MaintainanceRedirector != null) { 
                return this.MaintainanceRedirector.GetMaintainaceResult(account.VendorCode, account.Name);
            }

            var siteGuider = account.ToGameVendorSiteGuider();
            if (siteGuider == null) return new HttpNotFoundResult();

            var culture = CultureHelper.GetCurrentCulture();

            if (member == null){
                var accessAnonmyousResult = siteGuider.AccessAnonmyousPage(this.HttpContext.ApplicationInstance.Context, culture);
                if (!accessAnonmyousResult.Success && this.AnonmyousPageNotExistsRedirector != null)
                    return this.AnonmyousPageNotExistsRedirector.GetAnonmyousPageNotExistsResult(account.VendorCode, account.Name);
            }
            else {
                this.RecordAccessGameIP(account.Name);
                siteGuider.AccessMemberHomePage(member.ToGameVendorMember(), this.HttpContext.ApplicationInstance.Context, culture);
            }
                

            return View();
        }

        public static void ConfigureGamesRoute(RouteCollection routes, string urlFormat)
        {
            var g = DependencyFactory.Resolve<IGamesVendorAccessURLGenerator>();
            ConfigureGamesControllerRoute(routes, g.GamesAccessRouteName, urlFormat);
        }

        private static void ConfigureGamesControllerRoute(RouteCollection routes, string routeName, string urlFormat)
        {
            var controllerName = typeof(GameVendorAccessController).Name.Replace("Controller", "");
            var @namespace = typeof(GameVendorAccessController).Namespace;
            var url = urlFormat ?? "Games/{account}";

            routes.MapRoute(routeName, url, new { controller = controllerName, action = "Launch" }, new[] { @namespace });
        }
    }


}
