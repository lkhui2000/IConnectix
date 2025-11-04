using Autofac;
using Autofac.Integration.Web;
using IConnectix.Bonus.Front.UI;
using IConnectix.GameCenter;
using IConnectix.GameCenter.GameVendors;
using IConnectix.GameCenter.GameVendors.IBC;
using IConnectix.GameCenter.PaymentGateway;
using IConnectix.GameCenter.PaymentGateway.FundOutCheckers;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;

public partial class Global : IContainerProviderAccessor
{

    static IContainerProvider _containerProvider;
    public IContainerProvider ContainerProvider
    {
        get { return _containerProvider; }
    }

    public static IContainerProvider AutofacContainer
    {
        get {
            return _containerProvider;
        }
    }


    [Export("Application_Start", typeof(Action))]
    [ExportMetadata("Order", 2)]
    public void ConfigureAutofacContainer()
    {
        var builder = new ContainerBuilder();


        // Configure IConnectix.GameCenter.StartupManager
        StartupManager.SetupBuilder(builder);


        // Register PaymentProvider
        SetupPaymentProvider(builder);


        // Register GameVendorProvider
        SetupGameVendorProvider(builder);


        // Register SetupFundOutCheckers
        SetupFundOutCheckers(builder);


        var container = builder.Build();
        _containerProvider = new ContainerProvider(container);
    }

    private void SetupFundOutCheckers(ContainerBuilder builder)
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

    private void SetupGameVendorProvider(ContainerBuilder builder)
    {
        //builder.RegisterType<DummyGameVendorAccountProvider>()
        //    .Named<IGameVendorAccountProvider>("DUMMY")
        //    .SingleInstance();

        builder.RegisterType<IBCGameVendorAccountProvider>()
            .Named<IGameVendorAccountProvider>("IBC")
            .SingleInstance();

        //builder.RegisterType<AGGameVendorAccountProvider>()
        //    .Named<IGameVendorAccountProvider>("AG")
        //    .SingleInstance();

        //builder.RegisterType<PTGameVendorAccountProvider>()
        //    .Named<IGameVendorAccountProvider>("PT")
        //    .SingleInstance();

        //builder.RegisterType<ASGGameVendorAccountProvider>()
        //    .Named<IGameVendorAccountProvider>("ASG")
        //    .SingleInstance();

        //builder.RegisterType<GPGameVendorAcccountProvider>()
        //    .Named<IGameVendorAccountProvider>("W88")
        //    .SingleInstance();

        //builder.RegisterType<HostVendorAccountProvider>()
        //    .Named<IGameVendorAccountProvider>("HOST")
        //    .SingleInstance();

        //builder.RegisterType<GPKGameVendorAcccountProvider>()
        //   .Named<IGameVendorAccountProvider>("W88K")
        //   .SingleInstance();

        //builder.RegisterType<BMGameVendorAccountProvider>()
        //  .Named<IGameVendorAccountProvider>("BM")
        //  .SingleInstance();
    }

    private void SetupPaymentProvider(ContainerBuilder builder)
    {
        //throw new NotImplementedException();
    }



    public static void ConfigureAutofac()
    {
        var builder = new ContainerBuilder();


        var container = builder.Build();
        _containerProvider = new ContainerProvider(container);
    }


}


