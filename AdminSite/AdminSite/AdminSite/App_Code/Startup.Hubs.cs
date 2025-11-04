using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.Google;
using Owin;
using System;
using System.Web;




namespace AdminSite
{
    public partial class Startup 
    {
        public void ConfigureHubs(IAppBuilder app)
        {
            app.MapHubs();
            app.MapSignalR();
            //RouteTable.Routes.MapHubs();
        }
    }
}
