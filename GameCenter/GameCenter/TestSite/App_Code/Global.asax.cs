using Autofac;
using Autofac.Configuration;
using Autofac.Integration.Web;
using IConnectix.GameCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Web.Routing;

/// <summary>
/// Summary description for Global
/// </summary>
public class Global : HttpApplication, IContainerProviderAccessor
{
    // Provider that holds the application container.
    static IContainerProvider _containerProvider;

    // Instance property that will be used by Autofac HttpModules
    // to resolve and inject dependencies.
    public IContainerProvider ContainerProvider
    {
        get { return _containerProvider; }
    }

    protected void Application_Start(object sender, EventArgs e)
    {
        // Build up your application container and register your dependencies.
        var builder = new ContainerBuilder();
        //builder.RegisterType<SomeDependency>();
        // ... continue registering dependencies...
        //builder.RegisterType<AAA>().As<IAAA>();

        //builder.RegisterModule(new ConfigurationSettingsReader("autofac"));

        StartupManager.SetupBuilder(builder);


        // Once you're done registering things, set the container
        // provider up with your registrations.
        var container = builder.Build();
        _containerProvider = new ContainerProvider(container);
        StartupManager.SetContainer(container);


        ConfigureRoutes();
    }

    private void ConfigureRoutes()
    {
        //RouteTable.Routes.MapPageRoute("Hello", "APA/{AAA}", "~/Default.aspx");
        //IConnectix.GameCenter.PaymentGateway.RouteHandlers.FundInBackResponseRouteHandler.RegisterRoute(RouteTable.Routes, "what/{UID}");
        StartupManager.SetupPaymentRoute(RouteTable.Routes, "Development");
    }
}