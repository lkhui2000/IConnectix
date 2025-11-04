using AdminSite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.Optimization;
using System.Web.Routing;
using NotAClue.Web.DynamicData;
using System.Reflection;
using Autofac.Integration.Web;
using Autofac;
using System.ComponentModel.Composition;
using System.Threading;

public partial class Global : System.Web.HttpApplication
{
    public const string ApplicationName = "AdminSite";

    protected void Application_Start(object sender, EventArgs e)
    {
        RouteConfig.RegisterRoutes(RouteTable.Routes);
        BundleConfig.RegisterBundles(BundleTable.Bundles);
        DynamicData.BundleConfig.RegisterBundles(BundleTable.Bundles);

        //ConfigureMEFContainer();
        //ConfigureAutofacContainer();
        //ConfigureDynamicData();

        RunGlobalApplicationStart();
    }

    protected void Application_End(object sender, EventArgs e)
    {
 
    }

    protected void Application_Error(Object sender, EventArgs e)
    {
        Exception ex = Server.GetLastError();
        if (ex is ThreadAbortException)
            return;

        ex.LogIt("Application Error catch up.");
        //Response.Redirect("unexpectederror.htm");
    }

    protected void RunGlobalApplicationStart()
    {   
        var type = typeof(Global);
        var methods = type.GetMethods();

        methods.Where(x =>
        {
            var export = x.GetCustomAttribute<ExportAttribute>();
            return export != null && export.ContractName == "Application_Start" && export.ContractType == typeof(Action);
        })
        .OrderBy(x =>
        {
            var metadata = x.GetCustomAttribute<ExportMetadataAttribute>();
            return metadata != null && metadata.Name == "Order" ? Convert.ToInt32(metadata.Value) : 0;
        })
        .ToList().ForEach(x =>
        {
            x.Invoke(this, null);
        });

    }


}
