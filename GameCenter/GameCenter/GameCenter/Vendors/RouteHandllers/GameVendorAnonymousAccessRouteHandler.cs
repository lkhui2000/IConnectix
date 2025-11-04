using IConnectix.CommonLibrary.Helpers;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Compilation;
using System.Web.Routing;
using System.Web.UI;

namespace IConnectix.GameCenter.GameVendors.RouteHandllers
{
    public class GamesVendorAccessRouteHandler : IRouteHandler
    {
        public const string RouteName = "GamesVendorAccessRouteHandler";
        public VendorAccountManager VendorAccountManager { get; set; }

        public MemberManager MemberManager { get; set; }

        public IHttpHandler GetHttpHandler(RequestContext requestContext)
        {
            var account = this.GetAccountFromRequestContext(requestContext);

            if (account == null) goto PageNotFound;

            
            var siteGuider = account.ToGameVendorSiteGuider();
            var context = requestContext.HttpContext.ApplicationInstance.Context;

            var member = this.GetMemberFromRequestContext(requestContext);

            return new GameVendorSiteAccessHttpHandler() { Member = member, SiteGuider = siteGuider };

            PageNotFound :
            return new PageNotFoundHttpHandler();
        }

        protected VendorAccount GetAccountFromRequestContext(RequestContext requestContext)
        {
            var account =  requestContext.RouteData.Values["account"] as string;
            return this.VendorAccountManager.GetMemberPlayableGameVendorAccount(account);
        }

        protected Member GetMemberFromRequestContext(RequestContext requestContext)
        {
            var name = requestContext.HttpContext.User.Identity.Name;
            if (string.IsNullOrEmpty(name)) return null;
            return this.MemberManager.GetMember(name);
        }

        
        public static void RegisterRoute(RouteCollection routes, string urlformat)
        {
            var g = DependencyFactory.Resolve<IGamesVendorAccessURLGenerator>();
            
            var routeHandler = new GamesVendorAccessRouteHandler();
            routes.Add(g.GamesAccessRouteName, new Route(urlformat ?? "Games/{account}", routeHandler));
        }

        public class GameVendorSiteAccessHttpHandler : IHttpHandler
        {
            public Member Member { get; set; }
            public IGameVendorSiteGuider SiteGuider { get; set; }
            public bool IsReusable
            {
                get { return false; }
            }

            public void ProcessRequest(HttpContext context)
            {
                var culture = CultureHelper.GetCurrentCulture();
                if (this.Member == null)
                    this.SiteGuider.AccessAnonmyousPage(context, culture);
                else {
                    var member = this.Member.ToGameVendorMember();
                    this.SiteGuider.AccessMemberHomePage(member, context, culture);
                }
            }
        }

        public class PageNotFoundHttpHandler : IHttpHandler
        {
            public bool IsReusable
            {
                get { return false; }
            }

            public void ProcessRequest(HttpContext context)
            {
                context.Response.StatusCode = 404;
            }
        }
    }



    //class GameVendorAnonymousAccessRouteHandler
    //{
    //}
}
