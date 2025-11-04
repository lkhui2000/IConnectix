using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Routing;

namespace IConnectix.GameCenter.PaymentGateway.RouteHandlers
{
    public class FundInBackResponseRouteHandler : IRouteHandler
    {
        public const string RouteName = "FundInBackResponseRouteHandler";
        public FundInBackResponseRouteHandler()
            : this(new PaymentManager())
        { 
        }
        public FundInBackResponseRouteHandler(PaymentManager paymentManager)
        {
            this.PaymentManager = paymentManager;
        }

        public PaymentManager PaymentManager { get; set; }

        public static void RegisterRoute(RouteCollection routes, string urlformat)
        {
            routes.Add(RouteName, new Route(urlformat, new FundInBackResponseRouteHandler()));
        }

        public System.Web.IHttpHandler GetHttpHandler(RequestContext requestContext)
        {
            
            var uid = this.GetUIDFromRequestContext(requestContext);
            if (uid == null) goto PageNotFound;

            var context = requestContext.HttpContext.ApplicationInstance.Context;

            var result = this.PaymentManager.FundInProcessor.HandleFundInBackCallBack(uid.Value, context);
            if (result.Success)
                return new OKHttpHandler();

            PageNotFound :
            return new PageNotFoundHttpHandler();
        }

        protected Guid? GetUIDFromRequestContext(RequestContext requestContext)
        {
            var id = requestContext.RouteData.Values["UID"] as string;
            Guid retID = Guid.Empty;
            return (Guid.TryParse(id, out retID)) ? (Guid?)retID : null;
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

    public class OKHttpHandler : IHttpHandler
    {
        public bool IsReusable
        {
            get { return false; }
        }

        public void ProcessRequest(HttpContext context)
        {
            context.Response.StatusCode = 200;
        }
    }
}
