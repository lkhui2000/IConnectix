using IConnectix.GameCenter;
using Microsoft.Owin;
using Owin;
using System.Web.Mvc;

[assembly: OwinStartupAttribute("SuperKingdom.Startup", typeof(SuperKingdom.Startup))]
namespace SuperKingdom
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
            SetupAutofac(app);
            SetupLogging(app);
            SetupMailling(app);
            SetupFilter(app);
        }
    }
}
