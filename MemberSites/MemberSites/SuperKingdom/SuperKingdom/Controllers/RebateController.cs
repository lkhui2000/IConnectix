using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class RebateController : LocalizeController
    {
        public ILogger Logger { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        #region REBATE NEW

        // GET: Rebate
        public ActionResult Index()
        {
            return View();
        }

        public PartialViewResult RebateMenuTab(Member member)
        {
            return PartialView();
        }

        public ActionResult Rebate_WishList(Member member)
        {
            return View();
        }

        public ActionResult Rebate_RainyDay(Member member)
        {
            return View();
        }

        public ActionResult Rebate_RoyaltyPayout(Member member)
        {
            return View();
        }

        #endregion REBATE NEW

        #region REBATE OLD - TEMP  OBSOLETE

        public ActionResult RebateClaim()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public PartialViewResult RebateHistory(Member member, string DateFrom, string DateTo)
        {
            DateTime dateTimeFrom;
            DateTime dateTimeTo;

            if (DateTime.TryParse(DateFrom, out dateTimeFrom) && DateTime.TryParse(DateTo, out dateTimeTo))
            {
                if (DateTime.Compare(dateTimeFrom, dateTimeTo) > 0)
                {
                    dateTimeFrom = DateTime.Today.AddMonths(-1);
                    dateTimeTo = DateTime.Today;
                }
            }
            else
            {
                dateTimeFrom = DateTime.Today.AddMonths(-1);
                dateTimeTo = DateTime.Today;
            }

            try
            {
                IConnectix.GameCenter.Ranking.RankingManager r = new IConnectix.GameCenter.Ranking.RankingManager();
                r.RankingRepository = new IConnectix.GameCenter.Ranking.Repositories.RankingRepository();
                List<IConnectix.GameCenter.Ranking.DataModel.Get_Rebate_Settle_DateRange_ByMemberID_Result> RebateList = r.Get_Rebate_Settle_DateRange_ByMemberID(member.ID, dateTimeFrom, dateTimeTo.AddDays(1));
                return PartialView(RebateList);
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.StackTrace);
            }

            return PartialView(null);
        }

        public PartialViewResult RebateReleased(Member member)
        {
            try
            {
                IConnectix.GameCenter.Ranking.RankingManager r = new IConnectix.GameCenter.Ranking.RankingManager();
                r.RankingRepository = new IConnectix.GameCenter.Ranking.Repositories.RankingRepository();
                List<IConnectix.GameCenter.Ranking.DataModel.Get_RebateAmountByMemberID_Result> RebateList = r.Get_RebateAmountByMemberID(member.ID);

                return PartialView(RebateList);
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.StackTrace);
            }

            return PartialView(null);
        }

        [HttpPost]
        [Authorize]
        public JsonResult MemberClaimRebate(Member member)
        {
            try
            {
                IConnectix.GameCenter.Ranking.RankingManager r = new IConnectix.GameCenter.Ranking.RankingManager();
                r.RankingRepository = new IConnectix.GameCenter.Ranking.Repositories.RankingRepository();
                int rebateID = r.Settlement_RebateByMemberID(member.ID);

                if (rebateID == 0)
                {
                    return Json(new { returnResponce = true, returnMessage = Views.Rebate.Resources.RebateResource.eClaimRebateResultSuccess });
                }
                if (rebateID == 1)
                {
                    return Json(new { returnResponce = false, returnMessage = Views.Rebate.Resources.RebateResource.eClaimRebateResult1 });
                }
                if (rebateID == 2)
                {
                    return Json(new { returnResponce = false, returnMessage = Views.Rebate.Resources.RebateResource.eClaimRebateResultFail });
                }
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.StackTrace);
            }
            return Json(new { returnResponce = false, returnMessage = Views.Rebate.Resources.RebateResource.eClaimRebateResultFail });
        }

        #endregion REBATE OLD - TEMP  OBSOLETE
    }
}