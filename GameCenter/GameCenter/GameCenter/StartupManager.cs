using Autofac;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Routing;

using IConnectix.GameCenter.PaymentGateway.RouteHandlers;
using IConnectix.GameCenter.PaymentGateway.MVC.Controllers;

using IConnectix.GameCenter.DataModels.MVC;
using System.Web.Mvc;

namespace IConnectix.GameCenter
{
    public static class StartupManager
    {
        public static void SetupBuilder(ContainerBuilder builder)
        {
            DependencyFactory.SetupBuilder(builder);
        }

        public static void SetContainer(IContainer container) 
        {
            DependencyFactory.Container = container;
        }

        public static void SetupRoutes(RouteCollection table, string siteName, bool webForm = true, bool mvc = false)
        {
            SetupPaymentRoute(table, siteName, webForm, mvc);
            SetupGameVendorRoute(table, siteName, webForm, mvc);
        }

        public static void SetupGameVendorRoute(RouteCollection routes, string siteName, bool webForm = false, bool mvc = false)
        { 
            var p = DependencyFactory.Resolve<IGamesVendorAccessURLGenerator>();
            p.RegisterGameAccessRoute(routes, siteName, webForm, mvc);
        }

        public static void SetupPaymentRoute(RouteCollection routes, string siteName, bool webForm = false, bool mvc = false)
        {
            var p = DependencyFactory.Resolve<IFundInCallBackURLGenerator>();
            p.RegisterFundInRouteForFront(routes, siteName, webForm, mvc);
            p.RegisterFundInRouteForBack(routes, siteName, webForm, mvc);

            var o = DependencyFactory.Resolve<IFundOutCallBackURLGenerator>();
            o.RegisterFundOutRouteForFront(routes, siteName, webForm, mvc);
            o.RegisterFundOutRouteForBack(routes, siteName, webForm, mvc);
            o.RegisterFundOutRouteForCallPost(routes, siteName, webForm, mvc);
        }

        public static void SetupModelBinders(ModelBinderDictionary binders)
        {
            // Since is registered by Autofac so omit it  
            //binders.Add(typeof(MemberModelBinder), new MemberModelBinder());
            //binders.Add(typeof(MemberBankAccountModelBinder), new MemberBankAccountModelBinder());
        }

    }

}
