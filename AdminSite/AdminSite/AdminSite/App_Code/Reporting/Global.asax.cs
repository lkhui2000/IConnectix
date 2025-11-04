using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using System.Web.Routing;




public partial class Global
{

    
    [Export("Application_Start", typeof(Action))]
    [ExportMetadata("Order", 4)]
    public void ConfigureReporting()
    {
        var routes = RouteTable.Routes;
        routes.Add("Reporting", new Route("Reporting/{Report}.aspx", new IConnectix.CommonLibrary.Reporting.RouteHandler.ReportRouteHandler("~/Reporting/Report.aspx")));
    }

}