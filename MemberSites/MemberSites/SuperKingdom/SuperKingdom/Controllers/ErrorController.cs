using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter.Vendors.MVC.Controllers;
using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace SuperKingdom.Controllers
{
    public class ErrorController : LocalizeController//, IVendorMaintainancePathRedirector
    {
        // GET: Error
        [AllowAnonymous]
        public ActionResult Index()
        {
            ViewBag.customerServiceEmail = AppSettings.CustomerServiceEmail;
            ViewBag.liveChatUrl = AppSettings.LiveChatUrl;
            ViewBag.qqID = AppSettings.QQServiceNumber;
            ViewBag.skypeID = AppSettings.SkypeID;
            ViewBag.wechat = AppSettings.WeChatID;
            return View();
        }

        [AllowAnonymous]
        public ActionResult Restricted()
        {
            ViewBag.customerServiceEmail = AppSettings.CustomerServiceEmail;
            ViewBag.liveChatUrl = AppSettings.LiveChatUrl;
            ViewBag.qqID = AppSettings.QQServiceNumber;
            ViewBag.skypeID = AppSettings.SkypeID;
            ViewBag.wechat = AppSettings.WeChatID;
            return View();
        }

        [AllowAnonymous]
        public ActionResult Maintainance()
        {
            ViewBag.maintainanceDateTime = DateTime.Now.ToString("yyyy-MM-dd");
            ViewBag.mainTainanceFromTime = DateTime.Now.AddHours(-2).ToShortTimeString();
            ViewBag.mainTainanceToTime = DateTime.Now.AddHours(2).ToShortTimeString();
            ViewBag.customerServiceEmail = AppSettings.CustomerServiceEmail;
            ViewBag.liveChatUrl = AppSettings.LiveChatUrl;
            ViewBag.qqID = AppSettings.QQServiceNumber;
            ViewBag.skypeID = AppSettings.SkypeID;
            ViewBag.wechat = AppSettings.WeChatID;
            return View();
        }
    }

    public class Sk88VendorFailedLaunchingRedirector : IVendorMaintainancePathRedirector, IVendorAnonmyousPageNotExistsRedirector
    {
        public RedirectToRouteResult GetMaintainaceResult(string vendorCode, string accountName)
        {
            return new RedirectToRouteResult(new RouteValueDictionary(new { action = "Maintainance", controller = "Error" }));
        }

        public RedirectToRouteResult GetAnonmyousPageNotExistsResult(string vendorCode, string accountName)
        {
            return new RedirectToRouteResult(new RouteValueDictionary(new { action = "Maintainance", controller = "Error" }));
        }
    }
}