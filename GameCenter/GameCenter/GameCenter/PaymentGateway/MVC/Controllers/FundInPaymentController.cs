using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Routing;

namespace IConnectix.GameCenter.PaymentGateway.MVC.Controllers
{

    // Need proper display name
    public class FundInController : LocalizeController
    {
        
        public PaymentManager PaymentManager { get; set; }

        public MemberManager MemberManager { get; set; }


        public FundInController(PaymentManager paymentManager, MemberManager memberManager)
        {
            this.PaymentManager = paymentManager;
            this.MemberManager = memberManager;
        }

        public ActionResult FrontCallBack(Guid uid)
        {
            var result = this.PaymentManager.FundInProcessor.HandleFundInFrontCallBack(uid, this.HttpContext.ApplicationInstance.Context);
            if (!result.Success)
                return new HttpNotFoundResult();
            return View(result.Return);
        }

        public ActionResult BackCallBack(Guid uid)
        {
            var result = this.PaymentManager.FundInProcessor.HandleFundInBackCallBack(uid, this.HttpContext.ApplicationInstance.Context);
            if (!result.Success)
                return new HttpNotFoundResult();
            return Content("");
        }

        [Authorize]
        [HttpPost]
        public ActionResult Submit(Member member, decimal amount, string bankCode, string paymentProviderCode)
        {
            var result = this.PaymentManager.FundInProcessor.SubmitFundInPayment(member, bankCode, amount, this.HttpContext.ApplicationInstance.Context, paymentProviderCode);
            this.RecordDepositIP();
            return View(result);
        }
        /*
        public ActionResult SubmitPayment(int memberID, decimal amount, string bankCode)
        {
            var member = this.MemberManager.GetMember(memberID: memberID);
            var result = this.PaymentManager.FundInProcessor.SubmitFundInPayment(member, bankCode, amount, this.HttpContext.ApplicationInstance.Context);
            return View(result);
        }*/

        private static void ConfigureFundInPaymentControllerRoute(RouteCollection routes, string routeName, string urlFormat, string action)
        {
            //var routeName = typeof(FundInPaymentController).FullName;
            var controllerName = typeof(FundInController).Name.Replace("Controller", "");
            var @namespace = typeof(FundInController).Namespace;
            var url = urlFormat ?? "fundin/" + action + "/{uid}";

            routes.MapRoute(routeName, url, new { controller = controllerName, action = action }, new[] { @namespace });
        }

        public static void ConfigureFrontCallBackRoute(RouteCollection routes, string urlFormat)
        {
            var g = DependencyFactory.Resolve<IFundInCallBackURLGenerator>();
            ConfigureFundInPaymentControllerRoute(routes, g.FundInRouteNameForFront, urlFormat, "FrontCallBack");
        }

        public static void ConfigureBackCallBackRoute(RouteCollection routes, string urlFormat)
        {
            var g = DependencyFactory.Resolve<IFundInCallBackURLGenerator>();
            ConfigureFundInPaymentControllerRoute(routes, g.FundInRouteNameForBack, urlFormat, "BackCallBack");
        }

    }


}
