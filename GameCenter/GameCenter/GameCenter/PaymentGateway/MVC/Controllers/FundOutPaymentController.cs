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
    public class FundOutController : LocalizeController
    {
        
        public PaymentManager PaymentManager { get; set; }

        public MemberManager MemberManager { get; set; }


        public FundOutController(PaymentManager paymentManager, MemberManager memberManager)
        {
            this.PaymentManager = paymentManager;
            this.MemberManager = memberManager;
        }

        public ActionResult FrontCallBack(Guid uid)
        {
            var result = this.PaymentManager.FundOutProcessor.HandleFundOutFrontCallBack(uid, this.HttpContext.ApplicationInstance.Context);
            if (!result.Success)
                return new HttpNotFoundResult();
            return View(result.Return);
        }

        public ActionResult BackCallBack(Guid uid)
        {
            var result = this.PaymentManager.FundOutProcessor.HandleFundOutBackCallBack(uid, this.HttpContext.ApplicationInstance.Context);
            if (!result.Success)
                return new HttpNotFoundResult();
            return Content("");
        }

        [Authorize]
        [HttpPost]
        public JsonResult Submit(Member member, MemberBankAccount bankAccount, decimal amount, string paymentProviderCode = null)
        {
            //Pending Transaction Check
            bool IsExistsPendingTransaction = this.PaymentManager.PaymentRepository.PendingPaymentExist(member, false, 1, null, null);
            if (!IsExistsPendingTransaction)
            {
                return Json(new { success = false, result = "Pending" }, JsonRequestBehavior.AllowGet);
            }

            var result = this.PaymentManager.FundOutProcessor.HandleFundOutPayment(member, bankAccount, amount, this.HttpContext.ApplicationInstance.Context, paymentProviderCode);
          
            this.RecordWithdrawIP();

            if (result.Success)
                return Json(new { success = true, result = "Processing", TransactionID = result.Return.ID }, JsonRequestBehavior.AllowGet);
            else
                return Json(new { success = false, result = "Failed", Errors = result.ValidationResults.ToList().ConvertAll(x => x.ErrorMessage) }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult CallPost(Guid uid)
        {
            var resuklt = this.PaymentManager.FundOutProcessor.HandleFundOutCallPost(uid, this.HttpContext.ApplicationInstance.Context);
            if (!resuklt.Success) {
                return this.HttpNotFound();
            }
            return View();

        }

        private static void ConfigureFundOutPaymentControllerRoute(RouteCollection routes, string routeName, string urlFormat, string action)
        {
            //var routeName = typeof(FundInPaymentController).FullName;
            var controllerName = typeof(FundOutController).Name.Replace("Controller", "");
            var @namespace = typeof(FundOutController).Namespace;
            var url = urlFormat ?? "fundout/" + action + "/{uid}";

            routes.MapRoute(routeName, url, new { controller = controllerName, action = action }, new[] { @namespace });
        }

        public static void ConfigureFrontCallBackRoute(RouteCollection routes, string urlFormat)
        {
            var g = DependencyFactory.Resolve<IFundOutCallBackURLGenerator>();
            ConfigureFundOutPaymentControllerRoute(routes, g.FundOutRouteNameForFront, urlFormat, "FrontCallBack");
        }

        public static void ConfigureBackCallBackRoute(RouteCollection routes, string urlFormat)
        {
            var g = DependencyFactory.Resolve<IFundOutCallBackURLGenerator>();
            ConfigureFundOutPaymentControllerRoute(routes, g.FundOutRouteNameForBack, urlFormat, "BackCallBack");
        }

        public static void ConfigureCallPostRoute(RouteCollection routes, string urlFormat)
        {
            var g = DependencyFactory.Resolve<IFundOutCallBackURLGenerator>();
            ConfigureFundOutPaymentControllerRoute(routes, g.FundOutRouteNameForCallPost, urlFormat, "CallPost");
        }

    }


}
