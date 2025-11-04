using IConnectix.CommonLibrary.Logging;
using SuperKingdom.App_Start;
using System;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.WebPages;

namespace SuperKingdom
{
    public class MvcApplication : System.Web.HttpApplication
    {
        //private NLog.Logger KDPLog = NLog.LogManager.GetLogger("KDPLog");
        private ILogger logger = LogManager.Instance.Logger;

        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            ModelBinderConfig.RegisterBinders(ModelBinders.Binders);
            DisplayModeProviderConfig.RegisterDisplayMode(DisplayModeProvider.Instance);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        protected void Application_Error(object sender, EventArgs e)
        {
            var app = sender as HttpApplication;
            string PageUrl = Request.Url.ToString();

            Exception lastEx = Server.GetLastError().GetBaseException();

            if (lastEx is HttpException)
            {
                if ((lastEx as HttpException).GetHttpCode() != 404)
                    //DB Logging
                    logger.LogError(lastEx, lastEx.Message);
                else
                {  //TEXT FILE LOGGING
                }
            }
            else
            {
                //DB Logging
                logger.LogError(lastEx, lastEx.Message);
            }

            NLog.Logger KDPLog = NLog.LogManager.GetLogger("KDPLog");
            KDPLog.Error("Ex.MEssage:" + lastEx.Message + "|StackTrace:" + lastEx.StackTrace + "|InnerException:" + lastEx.InnerException);

            app.Response.Redirect("~/Error/Index");
        }
    }
}