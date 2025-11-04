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
using SuperKingdom.Controllers;
using System.Web.Routing;
using System.Web;
using IConnectix.GameCenter.PaymentProviders.Dummy;
using IConnectix.GameCenter.PaymentGateway;

using IConnectix.GameCenter.GameVendors;
using IConnectix.GameCenter.GameVendors.Dummy;
using IConnectix.GameCenter.GameVendors.IBC;
using IConnectix.GameCenter.GameVendors.Host;
using IConnectix.GameCenter.PaymentProviders.Payment365;
using IConnectix.GameCenter.GameVendors.AG;
using IConnectix.GameCenter.PaymentProviders.Offline;
using IConnectix.GameCenter.GameVendors.PT;
using IConnectix.GameCenter.PaymentGateway.FundOutCheckers;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.Logging.NLogger;




namespace SuperKingdom
{
    public partial class Startup
    {
        protected void SetupLogging(IAppBuilder app)
        {
            //LogManager.Instance.Logger = DependencyResolver.Current.GetService<ILogger>();
            //LogManager.Instance.Logger = new NLogLogger() {  };
            LogManager.Instance.Logger = DependencyResolver.Current.GetService<ILogger>();
        }


    }
}
