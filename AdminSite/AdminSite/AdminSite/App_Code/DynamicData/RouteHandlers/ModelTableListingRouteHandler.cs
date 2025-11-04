using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Compilation;
using System.Web.DynamicData;
using System.Web.Routing;
using System.Web.UI;

namespace DynamicData.RouteHandlers
{

    public class MetaModelsRoute : Route 
    {
        //public const string RouteName = "ModelTableListingRoute";
        public MetaModelsRoute(string url) : base(url, new MetaModelsRouteHandler()) 
        { 
        }
    }
    public class MetaModelsRouteHandler : IRouteHandler
    {

        private static object contextKey = new object();
        public Dictionary<string, MetaModel> MetaModels { get; set; }
        public IHttpHandler GetHttpHandler(RequestContext requestContext)
        {
            var name = this.GetRequestingModelName(requestContext);
            var path = this.GetModelTableListingPageVirtualPath(name);
            var page = BuildManager.CreateInstanceFromVirtualPath(path, typeof(Page)) as Page;
            return page;
        }

        public virtual string GetModelTableListingPageVirtualPath(string modelName)
        {
            return "~/DynamicData/Tables.aspx";
        }

        public static MetaModel GetModel(HttpContext context)
        {
            var name = context.Request.RequestContext.RouteData.Values["model"] as string;
            if (string.IsNullOrEmpty(name)) {
                var table = DynamicDataRouteHandler.GetRequestMetaTable(context);
                if (table != null) {
                    return table.Model;
                }
                return null;
            };
            return Global.MetaModels[name];
        }

        public static string GetModelName(HttpContext context)
        {
            var name = context.Request.RequestContext.RouteData.Values["model"] as string;
            if (string.IsNullOrEmpty(name))
            {
                var table = DynamicDataRouteHandler.GetRequestMetaTable(context);
                if (table != null)
                {
                    return table.Model.GetModelName();
                }
                return null;
            };
            return name;
        }

        private string GetRequestingModelName(RequestContext requestContext)
        {
            var name = requestContext.RouteData.Values["model"] as string;
            if (!string.IsNullOrEmpty(name)) 
                return name;

            return null; 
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