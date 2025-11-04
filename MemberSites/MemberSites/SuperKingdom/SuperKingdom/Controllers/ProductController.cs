using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using SuperKingdom.Classes;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class ProductController : LocalizeController
    {
        public ISiteCoordinator SiteCoordinator { get; set; }

        public ProductController(ISiteCoordinator siteCoodinator)
        {
            this.SiteCoordinator = siteCoodinator;
        }

        public ActionResult Index()
        {
            return RedirectToAction("Index", "Home");
        }

        public ActionResult Casino()
        {
            //AG WEB = 0, AG MOBILE = 11
            ViewBag.AGCasinoUrl = AppSettings.Game_AG_URL + "?type=" + (isMobileDevice() ? "11" : "0") + "&mobileWeb=web";
            ViewBag.W88CasinoUrl = AppSettings.Game_W88_URL + "?gameProvider=CASINO&playMode=real";
            ViewBag.BMCasinoUrl = AppSettings.Game_BM_URL;
            return View();
        }

        //public ActionResult Keno()
        //{
        //    return View();
        //}

        public ActionResult SportBook(string sbType)
        {
            if (!string.IsNullOrEmpty(sbType))
            {
                ViewData["ClassBG"] = sbType;
                if (sbType == "asg")
                {
                    ViewData["SportBookURL"] = AppSettings.Game_ASG_URL;
                }
                else if (sbType == "w88")
                {
                    ViewData["SportBookURL"] = AppSettings.Game_W88_URL + "?gameProvider=SBTECH&playMode=real&sbView=ASIAN";
                }
                else if (sbType == "im")
                {
                    ViewData["SportBookURL"] = AppSettings.Game_IMSPORT_URL;
                }
                else
                {
                    ViewData["SportBookURL"] = AppSettings.Game_IBC_URL;
                }
            }
            else
            {
                ViewData["ClassBG"] = "ibc";
                ViewData["SportBookURL"] = Utilities.Get_Games_IBC_URL();
            }
            return View();
        }

        public ActionResult SportBookLandingPage()
        {
            return View();
        }

        private bool isMobileDevice()
        {
            return Request.Browser.IsMobileDevice ? true : false;
        }
    }
}