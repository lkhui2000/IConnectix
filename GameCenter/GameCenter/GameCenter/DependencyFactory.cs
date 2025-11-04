using Autofac;
using Autofac.Configuration;
using Autofac.Integration.Mvc;
using Autofac.Extras.DynamicProxy2;
using Castle.DynamicProxy;

using IConnectix.CommonLibrary.Helpers;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.DataModels.MVC;
using IConnectix.GameCenter.GameVendors;
using IConnectix.GameCenter.GameVendors.Host;
//using IConnectix.GameCenter.Loggging;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.Logging.NLogger;
using IConnectix.GameCenter.Repositories;
using IConnectix.GameCenter.Interceptors;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;
using IConnectix.GameCenter.Content;
using IConnectix.GameCenter.PaymentGateway;
using IConnectix.GameCenter.Security.MVC;





namespace IConnectix.GameCenter
{
    public class DependencyFactory
    {
        internal static IContainer Container { get; set; }

        static DependencyFactory()
        {
            var builder = new ContainerBuilder();

            SetupBuilder(builder);
            //builder.RegisterModule(new ConfigurationSettingsReader("autofac"));

            Container = builder.Build();
        }

        internal static void SetupBuilder(ContainerBuilder builder)
        {
            // setup ILogger
            builder.RegisterType<NLogLogger>()
                .As<ILogger>();



            // Setup ISiteCoordinator
            builder.RegisterType<SiteManager>()
                .As<ISiteCoordinator>()
                .As<ISiteDataStore>()
                .SingleInstance()
                //.InstancePerRequest()
                .AsSelf()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<MemberManager>()
                .SingleInstance()
                //.InstancePerRequest()
                .As<IMemberManager>()
                .AsSelf()
                .PropertiesAutowired();

            builder.RegisterType<VendorAccountManager>()
                .As<IVendorAccountAssociator>()
                .As<IMemberGameVendorAccountSearcher>()
                .As<IGamesVendorAccessURLGenerator>()
                .SingleInstance()
                //.InstancePerRequest()
                .AsSelf()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<TransferManager>()
                .As<IBalanceUpdateExecutor>()
                .As<ITransferExecutor>()
                .As<IGameVendorAccountBalanceUpdater>()
                .As<IMemberTransferProcessor>()
                .As<IMemberTransferExecutor>()
                .As<IDepositFailedVendorAccountReplacer>()
                .As<IVendorTransferExecutor>()
                .SingleInstance()
                //.InstancePerRequest()
                .AsSelf()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            //IFundInCallBackURLGenerator, IFundInProcessor, IPaymentAccountSelector
            //IFundOutCallBackURLGenerator, IFundOutProcessor
            builder.RegisterType<PaymentManager>()
                .As<IPaymentAccountSelector>()
                .As<IFundInCallBackURLGenerator>()
                .As<IFundInProcessor>()
                .As<IFundOutCallBackURLGenerator>()
                .As<IFundOutProcessor>()
                .As<IPaymentStore>()
                .As<IOfflineDepositManager>()
                .As<IFundOutCheckManager>()
                .SingleInstance()
                //.InstancePerRequest()
                .AsSelf()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);


            builder.RegisterType<ContentManager>()
                .As<IContentComposer>()
                .SingleInstance()
                .AsSelf()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);


            builder.RegisterType<IPKeeper>()
                .As<IIPKeeper>()
                .SingleInstance()
                .AsSelf()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);


            builder.RegisterType<MessageManager>()
                .As<IMessageManager>()
                .SingleInstance()
                .AsSelf()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            #region Register Interceptors

            RegisterInterceptors(builder);

            #endregion


            #region Register GameVendorAccountProviders

            RegisterHostGameVendorAccountProvider(builder);
            RegisterExternalGameVendorAccountProviders(builder);

            #endregion


            #region Register ModelBinder


            AssemblyScanner.ScanAndAction<IModelBinder>(typeof(StartupManager).Assembly, x =>
            {
                var method = x.GetMethod("RegisterModelBinder", BindingFlags.Public | BindingFlags.Static | BindingFlags.InvokeMethod);
                if (method == null)
                    return;
                method.Invoke(null, new object[] { builder });
            });
            
            // Register ModelBinder
            /*
            builder.RegisterType<MemberModelBinder>()
                .AsSelf()
                .AsModelBinderForTypes(typeof(Member))
                .As<IModelBinder>()
                .SingleInstance()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
            
            builder.RegisterType<MemberBankAccountModelBinder>()
                .AsSelf()
                .AsModelBinderForTypes(typeof(MemberBankAccount))
                .As<IModelBinder>()
                .SingleInstance()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);

            builder.RegisterType<VendorAccountModelBinder>()
                .AsSelf()
                .AsModelBinderForTypes(typeof(VendorAccount))
                .As<IModelBinder>()
                .SingleInstance()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
            */
            #endregion


            #region Register Filters

            builder.RegisterType<MemberMultipleLoginPreventerFilter>()
                .AsSelf()
                .SingleInstance()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies); 

            #endregion

            #region Register Repositories


            // Register Repositories
            builder.RegisterType<MemberBalanceRepository>()
                .As<IMemberBalanceRepository>()
                .SingleInstance();
                //.InstancePerRequest();

            builder.RegisterType<MemberRepository>()
                .As<IMemberRepository>()
                .SingleInstance();
                //.InstancePerRequest();

            builder.RegisterType<MemberTransferRepository>()
                .As<IMemberTransferRepository>()
                .SingleInstance();
                //.InstancePerRequest();

            builder.RegisterType<PaymentRepository>()
                .As<IPaymentRepository>()
                .SingleInstance();
                //.InstancePerRequest();

            builder.RegisterType<SiteRepository>()
                .As<ISiteRepository>()
                .SingleInstance();
                //.InstancePerRequest();

            builder.RegisterType<VendorAccountCurrentRepository>()
                .As<IVendorAccountCurrentRepository>()
                .SingleInstance();
                //.InstancePerRequest();

            builder.RegisterType<VendorAccountTransferRepository>()
                .As<IVendorAccountTransferRepository>()
                .SingleInstance();
                //.InstancePerRequest();

            builder.RegisterType<VendorAccountRepository>()
                .As<IVendorAccountRepository>()
                .SingleInstance();
                //.InstancePerRequest();

            builder.RegisterType<ContentTemplateRepository>()
                .As<IContentTemplateRepository>()
                .SingleInstance();

            builder.RegisterType<MessageRepository>()
                .As<IMessageRepository>()
                .SingleInstance();

            builder.RegisterType<BetHistoryRepository>()
                .As<IBetHistoryRepository>()
                .SingleInstance();


            builder.RegisterType<AdjustmentRepository>()
                .As<IAdjustmentRepository>()
                .SingleInstance();
            
            builder.RegisterType<OfflineDepositRepository>()
                .As<IOfflineDepositRepository>()
                .SingleInstance();


            builder.RegisterType<IPRepository>()
                .As<IIPRepository>()
                .SingleInstance();

            builder.RegisterType<MemberMultipleLoginPreventerRepository>()
                .As<IMemberMultipleLoginPreventerRepository>()
                .SingleInstance();


            #endregion

        }




        internal static void RegisterInterceptors(ContainerBuilder builder)
        {
            //builder.RegisterType<GameVendorAccountProxyExceptionInterceptor>()
            //    .PropertiesAutowired()
            //    .SingleInstance();

            builder.RegisterType<GameVendorAccountProviderExceptionInterceptor>()
                .PropertiesAutowired();

            /*
            builder.RegisterType<GameVendorAccountProxy>()
                .PropertiesAutowired()
                .EnableInterfaceInterceptors()
                .InterceptedBy(typeof(GameVendorAccountProxyExceptionInterceptor))
                .SingleInstance();
             */ 
                //.InstancePerLifetimeScope();

        }

        internal static void RegisterHostGameVendorAccountProvider(ContainerBuilder builder)
        {
            builder.RegisterType<HostVendorAccountProvider>()
                .Named<IGameVendorAccountProvider>("HOST")
                .SingleInstance();

            builder.RegisterType<MainGameVendorAccount>()
                .As<IGameVendorAccount>()
                .PropertiesAutowired(PropertyWiringOptions.AllowCircularDependencies);
        }  

        internal static void RegisterExternalGameVendorAccountProviders(ContainerBuilder builder)
        {
            var re = new Regex(@"GameVendor\.([^,]*)\,\s*", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline);

            AppDomain.CurrentDomain.GetAssemblies().ToList().ForEach(x =>
            {
                var ms = re.Matches(x.FullName);
                if (ms.Count == 0)
                    return;
                var name = ms[0].Groups[1].Value.ToUpper();
                AssemblyScanner.ScanAndAction<IGameVendorAccountProvider>(x, y =>
                {
                    builder.RegisterType(y)
                        .Named(name, typeof(IGameVendorAccountProvider))
                        .EnableInterfaceInterceptors()
                        .InterceptedBy(typeof(GameVendorAccountProviderExceptionInterceptor))
                        .SingleInstance();
                });


            });
        }


        public static T Resolve<T>() 
        {
            return Container.Resolve<T>();
        }

        public static T Resolve<T>(string named)
        {
            return Container.ResolveNamed<T>(named);
        }
    }
}
