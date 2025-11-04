using IConnectix.CommonLibrary.MVC;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class PromotionController : LocalizeController
    {
        //// GET: Promotion
        public ActionResult Index(string target)
        {
            if (string.IsNullOrEmpty(target))
            {
                target = "All";
            }

            ViewBag.target = target.ToUpper();

            return View();
        }

        public PartialViewResult HeaderNavigation()
        {
            return PartialView();
        }

        public PartialViewResult GDPromotion()
        {
            return PartialView();
        }

        public PartialViewResult PTPromotion()
        {
            return PartialView();
        }

        public PartialViewResult SPPromotion()
        {
            return PartialView();
        }
        public PartialViewResult OTHPromotion()
        {
            return PartialView();
        }
        public PartialViewResult DWPromotion()
        {
            return PartialView();
        }
        public PartialViewResult KENOPromotion()
        {
            return PartialView();
        }
        public PartialViewResult SLOTPromotion()
        {
            return PartialView();
        }
    }
}