using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Compilation;
using System.Web.Routing;
using System.Web.UI;

namespace IConnectix.GameCenter.PaymentGateway.RouteHandlers
{
    public interface IFundOutFrontStatus
    {
        Payment Payment{get; set;}
    }
    public class FundOutFrontResponseRouteHandler : IRouteHandler
    {
        public const string RouteName = "FundInBackResponseRouteHandler";

        public PaymentManager PaymentManager { get; set; }

        public FundOutFrontResponseRouteHandler()
            : this(new PaymentManager())
        { 
        }
        public FundOutFrontResponseRouteHandler(PaymentManager paymentManager)
        {
            this.PaymentManager = paymentManager;
        }

        public static void RegisterRoute(RouteCollection routes, string urlformat)
        {
            routes.Add(RouteName, new Route(urlformat, new FundInFrontResponseRouteHandler()));
        }

        public IHttpHandler GetHttpHandler(RequestContext requestContext)
        {
            var uid = this.GetUIDFromRequestContext(requestContext);
            if (uid == null) goto PageNotFound;

            var context = requestContext.HttpContext.ApplicationInstance.Context;

            var result = this.PaymentManager.FundInProcessor.HandleFundInFrontCallBack(uid.Value, context);
            if (!result.Success) goto PageNotFound;

            var statusPage = "~/PaymentFundOutStatus.aspx";
            var page = BuildManager.CreateInstanceFromVirtualPath(statusPage, typeof(Page)) as Page;
            var implemented = page as IFundInFrontStatus;
            if (implemented != null) implemented.Payment = result.Return;
            return page;
                
        PageNotFound:
            return new PageNotFoundHttpHandler();
        }

        protected Guid? GetUIDFromRequestContext(RequestContext requestContext)
        {
            var id = requestContext.RouteData.Values["UID"] as string;
            Guid retID = Guid.Empty;
            return (Guid.TryParse(id, out retID)) ? (Guid?)retID : null;
        }
    }
}
