using System;
using System.Threading.Tasks;
using Microsoft.Owin;
//using Microsoft.Owin.Extensions;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Host;
using Owin;
using Autofac;
using Autofac.Integration.Mvc;
using Autofac.Integration.Owin;
using System.Web.Mvc;
using System.Reflection;
using IConnectix.GameCenter;
using System.Web.Routing;
using System.Web;
using TestMVC;

using IConnectix.GameCenter.DataModels.MVC;
using IConnectix.GameCenter.PaymentProviders.Dummy;
using IConnectix.GameCenter.PaymentGateway;

using IConnectix.GameCenter.GameVendors.Dummy;
using IConnectix.GameCenter.GameVendors;
using IConnectix.GameCenter.GameVendors.Host;

namespace TestMVC
{
    public partial class Startup
    {
        protected void SetupAutofac(IAppBuilder app)
        {
            // For more information on how to configure your application, visit http://go.microsoft.com/fwlink/?LinkID=316888
            // please refer to http://autofac.readthedocs.org/en/latest/integration/mvc.html?highlight=mvc

            var builder = new ContainerBuilder();

            // GameCenter: Setup library to builder 
            StartupManager.SetupBuilder(builder);

            // Register Identity
            SetupIdentiy(builder);

            // Register your MVC controllers.
            builder.RegisterControllers(typeof(MvcApplication).Assembly);
            builder.RegisterControllers(typeof(StartupManager).Assembly);

            // Register your MVC ModelBinders.
            builder.RegisterModelBinders(Assembly.GetExecutingAssembly());
            builder.RegisterModelBinders(typeof(StartupManager).Assembly);
            builder.RegisterModelBinderProvider();


            // Register PaymentProvider
            SetupPaymentProvider(builder);


            // Register GameVendorProvider
            // SetupGameVendorProvider(builder);


            // Run other optional steps, like registering model binders,
            // web abstractions, etc., then set the dependency resolver
            // to be Autofac.
            var container = builder.Build();
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container));

            // GameCenter: Setup Container
            StartupManager.SetContainer(container);


            // OWIN MVC SETUP:
            // Register the Autofac middleware FIRST, then the Autofac MVC middleware.
            app.UseAutofacMiddleware(container);
            app.UseAutofacMvc();
        }

        protected void SetupPaymentProvider(ContainerBuilder builder)
        {
            builder.RegisterType<DummyPaymentAccountIntegratorProvider>()
                .Named<IPaymentAccountIntegratorProvider>("Dummy")
                .SingleInstance();
        }

        //protected void SetupGameVendorProvider(ContainerBuilder builder)
        //{

        //    builder.RegisterType<DummyGameVendorAccountProvider>()
        //        .Named<IGameVendorAccountProvider>("DUMMY")
        //        .SingleInstance();
        //}
        

        protected void SetupIdentiy(ContainerBuilder builder)
        {

            builder.Register<ApplicationUserManager>((c) =>
            {
                return HttpContext.Current.GetOwinContext().GetUserManager<ApplicationUserManager>();
            })
            .InstancePerRequest();

            builder.Register<ApplicationSignInManager>((c) =>
            {
                return HttpContext.Current.GetOwinContext().Get<ApplicationSignInManager>();
            }).InstancePerRequest();

        }
    }
}
