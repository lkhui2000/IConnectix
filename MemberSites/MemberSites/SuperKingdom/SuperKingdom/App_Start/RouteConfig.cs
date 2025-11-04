using IConnectix.GameCenter;
using IConnectix.GameCenter.GameVendors.AG.MVC;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Routing;

namespace SuperKingdom
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            // GameCenter: Setup Route

            var siteName = WebConfigurationManager.AppSettings["SiteName"] ?? "Development";
            StartupManager.SetupRoutes(routes, siteName, false, true);

            

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );

            // Site Reference
            AGSiteReferenceController.ConfigureAGSiteReferenceRoute(routes, "AGSiteReferenceRoute", siteName);

        }
    }
}
