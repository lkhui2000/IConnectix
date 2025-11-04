using Autofac;
using Autofac.Integration.Mvc;
using IConnectix.Bonus.Front.UI;
using IConnectix.CommonLibrary.IPServices;
using IConnectix.CommonLibrary.IPServices.Taobao;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.Logging.NLogger;
using IConnectix.GameCenter;
using IConnectix.GameCenter.GameVendors;
using IConnectix.GameCenter.GameVendors.AG;
using IConnectix.GameCenter.GameVendors.ASG;
using IConnectix.GameCenter.GameVendors.BM;
using IConnectix.GameCenter.GameVendors.BM1;
using IConnectix.GameCenter.GameVendors.BMC;
using IConnectix.GameCenter.GameVendors.Dummy;
using IConnectix.GameCenter.GameVendors.GP;
using IConnectix.GameCenter.GameVendors.GPK;
using IConnectix.GameCenter.GameVendors.Host;
using IConnectix.GameCenter.GameVendors.IBC;
using IConnectix.GameCenter.GameVendors.IMKeno;
using IConnectix.GameCenter.GameVendors.IMSlot;
using IConnectix.GameCenter.GameVendors.IMSport;
using IConnectix.GameCenter.GameVendors.PT;
using IConnectix.GameCenter.PaymentGateway;
using IConnectix.GameCenter.PaymentGateway.FundOutCheckers;
using IConnectix.GameCenter.PaymentProviders.Dummy;
using IConnectix.GameCenter.PaymentProviders.Offline;
using IConnectix.GameCenter.PaymentProviders.Payment365;
using IConnectix.GameCenter.PaymentProviders.Vision;
using IConnectix.GameCenter.Vendors.MVC.Controllers;

//using Microsoft.Owin.Extensions;
using Microsoft.AspNet.Identity.Owin;
using Owin;
using SuperKingdom.Classes;
using SuperKingdom.Controllers;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace SuperKingdom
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

            // Register ILogger
            SetupILoggers(builder);

            // Register Identity
            SetupIdentiy(builder);

            // Register your MVC controllers.
            builder.RegisterControllers(typeof(MvcApplication).Assembly);
            builder.RegisterControllers(typeof(StartupManager).Assembly);

            // Register your MVC ModelBinders.
            builder.RegisterModelBinders(Assembly.GetExecutingAssembly());
            builder.RegisterModelBinders(typeof(StartupManager).Assembly);
            builder.RegisterModelBinderProvider();

            // Register your MVC Filters.
            builder.RegisterFilterProvider();

            // Register PaymentProvider
            SetupPaymentProvider(builder);

            // Register GameVendorProvider
            SetupGameVendorProvider(builder);

            // Register SetupFundOutCheckers
            SetupFundOutCheckers(builder);

            // Register GameLaunchingFailedRedirectors
            SetupGameLaunchingFailedRedirectors(builder);

            // Register IPServices
            SetupIPServices(builder);

            // Register MemberActionTracer
            SetupMemberActionTracer(builder);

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

        protected void SetupIPServices(ContainerBuilder builder)
        {
            builder.RegisterType<TaobaoIPServicer>()
                .As<IIPServicer>()
                .InstancePerDependency();
        }

        protected void SetupMemberActionTracer(ContainerBuilder builder)
        {
            builder.RegisterType<NLogMemberActionTracer>()
                .As<IMemberActionTracer>()
                .InstancePerDependency();
        }

        protected void SetupGameLaunchingFailedRedirectors(ContainerBuilder builder)
        {
            builder.RegisterType<Sk88VendorFailedLaunchingRedirector>()
                .As<IVendorMaintainancePathRedirector>()
                .SingleInstance();

            builder.RegisterType<Sk88VendorFailedLaunchingRedirector>()
                .As<IVendorAnonmyousPageNotExistsRedirector>()
                .SingleInstance();
        }

        protected void SetupFundOutCheckers(ContainerBuilder builder)
        {
            builder.RegisterType<SubmitHolderFundOutChecker>()
                .As<IFundOutChecker>()
                .InstancePerDependency();

            builder.RegisterType<MemberAccountBalancesChecker>()
                .As<IFundOutChecker>()
                .InstancePerDependency()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            //builder.RegisterType<MemberMainBalanceChecker>()
            //    .As<IFundOutChecker>()
            //    .InstancePerDependency()
            //    .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<AmountFundOutChecker>()
                .As<IFundOutChecker>()
                .InstancePerDependency()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<MemberBankAccountChecker>()
                .As<IFundOutChecker>()
                .InstancePerDependency()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<MemberBankAccountUserNameMatchChecker>()
                .As<IFundOutChecker>()
                .InstancePerDependency()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<EligibleStakesChecker>()
                .As<IFundOutChecker>()
                .AsSelf()
                .InstancePerDependency()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<MemberBetHistorySummaryChecker>()
                .As<IFundOutChecker>()
                .AsSelf()
                .InstancePerDependency()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<MemberBonusChecker>()
                .As<IFundOutChecker>()
                .AsSelf()
                .InstancePerDependency()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
        }

        protected void SetupILoggers(ContainerBuilder builder)
        {
            builder.RegisterType<NLogLogger>()
                .As<ILogger>()
                .SingleInstance()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<SiteLogIdentity>()
                .As<ILogIdentity>()
                .SingleInstance()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
        }

        protected void SetupGameVendorProvider(ContainerBuilder builder)
        {
            builder.RegisterType<DummyGameVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("DUMMY")
                .SingleInstance();

            builder.RegisterType<IBCGameVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("IBC")
                .SingleInstance();

            builder.RegisterType<AGGameVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("AG")
                .SingleInstance();

            builder.RegisterType<PTGameVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("PT")
                .SingleInstance();

            builder.RegisterType<ASGGameVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("ASG")
                .SingleInstance();

            builder.RegisterType<GPGameVendorAcccountProvider>()
                .Named<IGameVendorAccountProvider>("W88")
                .SingleInstance();

            builder.RegisterType<HostVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("HOST")
                .SingleInstance();

            builder.RegisterType<GPKGameVendorAcccountProvider>()
               .Named<IGameVendorAccountProvider>("W88K")
               .SingleInstance();

            builder.RegisterType<BMGameVendorAccountProvider>()
              .Named<IGameVendorAccountProvider>("BM")
              .SingleInstance();

            builder.RegisterType<BM1GameVendorAccountProvider>()
            .Named<IGameVendorAccountProvider>("BM1")
            .SingleInstance();

            builder.RegisterType<BMCGameVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("BMC")
                .SingleInstance();

            builder.RegisterType<IMKenoGameVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("IMKENO")
                .SingleInstance();

            builder.RegisterType<IMSlotGameVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("IMSLOT")
                .SingleInstance();

            builder.RegisterType<IMSportGameVendorAccountProvider>()
              .Named<IGameVendorAccountProvider>("IMSPORT")
              .SingleInstance();
        }

        protected void SetupPaymentProvider(ContainerBuilder builder)
        {
            builder.RegisterType<DummyPaymentAccountIntegratorProvider>()
                .Named<IPaymentAccountIntegratorProvider>("Dummy")
                .SingleInstance();

            builder.RegisterType<Payment365PaymentAccountIntegratorProvider>()
                .Named<IPaymentAccountIntegratorProvider>("Pay365")
                .SingleInstance();

            builder.RegisterType<OfflinePaymentAccountIntegratorProvider>()
                .Named<IPaymentAccountIntegratorProvider>("Offline")
                .SingleInstance();

            builder.RegisterType<VisionPaymentAccountIntegratorProvider>()
                .Named<IPaymentAccountIntegratorProvider>("Vision")
                .SingleInstance();
        }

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