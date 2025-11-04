using IConnectix.CommonLibrary.MVC;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class HelpController : LocalizeController
    {
        public ActionResult AboutUs()
        {
            return View();
        }

        public ActionResult QA(string tab)
        {
            ViewData["tab"] = string.IsNullOrEmpty(tab) ? "" : tab;
            return View();
        }

        public ActionResult ResponsibleGambling()
        {
            return View();
        }

        public ActionResult RuleAndRegulation()
        {
            return View();
        }

        public ActionResult PrivacyPolicy()
        {
            return View();
        }

        public ActionResult ContactUs()
        {
            ViewBag.LiveChatUrl = AppSettings.LiveChatUrl;
            ViewBag.CustomerServiceEmail = AppSettings.CustomerServiceEmail;
            ViewBag.QQ = AppSettings.QQServiceNumber;
            ViewBag.WeChat = AppSettings.WeChatID;
            ViewBag.Skype = AppSettings.SkypeID;

            return View();
        }

        public PartialViewResult HeaderNavigation()
        {
            return PartialView();
        }
    }
}