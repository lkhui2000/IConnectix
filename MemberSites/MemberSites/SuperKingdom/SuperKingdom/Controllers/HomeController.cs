using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Extensions;
using IConnectix.GameCenter.Ranking;
using IConnectix.GameCenter.Traces.MVC;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class HomeController : LocalizeController
    {
        public VendorAccountManager VendorAccountManager { get; set; }

        public IMessageManager MessageManager { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        public ILogger Logger { get; set; }

        public HomeController(VendorAccountManager vendorAccountManager, MessageManager messageManager, ISiteCoordinator siteCoordinator, ILogger logger)
        {
            this.VendorAccountManager = vendorAccountManager;
            this.MessageManager = messageManager;
            this.SiteCoordinator = siteCoordinator;
            this.Logger = logger;
        }

        [MemberActionTrace("Visit Home Page")]
        public ActionResult Index(Member member, int pageIndex = 1, int pageSize = 10)
        {
            //FOR WISHLIST POP UP AFTER REGISTER AND ANNOLYMUS SUBMMIT PURPOSE
            if (!string.IsNullOrEmpty(HttpContext.Request.QueryString["wl"]))
            {
                ViewData["wsKey"] = HttpContext.Request.QueryString["wl"].ToString();
            }
            else
            {
                ViewData["wsKey"] = string.Empty;
            }

            if (member != null)
                this.TraceMemberAction(member.ID.ToString() + ":Login Page");
            else
            {
                //FOR MOBILE VERSION DETECT REQUIRE LOGIN
                if (!string.IsNullOrEmpty(Request.QueryString["ReturnUrl"]))
                {
                    TempData["LoginErrorModel"] = Views.Account.Resources.Login_cshtml.errorMessage_SessionLogout;
                }
            }

            //FOR Affiliate Checking
            if (!string.IsNullOrEmpty(HttpContext.Request.QueryString["aff"]))
            {
                Session["AffSiteCode"] = HttpContext.Request.QueryString["aff"].ToString();
            }
           

            #region HOME PAGE ANNOUNCEMENT

            //try
            //{
            //    ViewBag.AnnaucementList = null;
            //    ViewData["AnnaucementMessage"] = string.Empty;

            //    var culture = SiteCoordinator.GetCurrenctCulture();
            //    int totalPage = 0;
            //    var messages = MessageManager.GetSiteMessages(member, SiteCoordinator.GetCurrenctCulture(), out totalPage, pageSize, pageIndex);

            //    if (messages != null && messages.ToList().Count() > 0)
            //    {
            //        foreach (var item in messages.ToList())
            //        {
            //            ViewData["AnnaucementMessage"] += "    ***" + item.Details;
            //        }
            //        ViewBag.AnnaucementList = messages.ToList();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ex.LogIt(ex.Message);
            //}

            #endregion HOME PAGE ANNOUNCEMENT

            RankingManager ranking = new RankingManager();

            var listRanking = ranking.GetProfitRandomizerVariable();
            ViewData["RamdomizerProfit"] = listRanking.NetProfitAmt == null ? 0 : listRanking.NetProfitAmt;
            ViewData["RamdomizerMaxProfit"] = (listRanking.MaxMinPerc * listRanking.NetProfitAmt) + listRanking.NetProfitAmt;

            return View();
        }

        [MemberActionTrace("Member Progress call")]
        public PartialViewResult MemberProgress(Member member)
        {
            #region RANKIGN DATA DISPLAY AFTER LOGIN AT HOME PAGE

            try
            {
                decimal WishList_ClaimValue = 0;
                decimal Bonus_ClaimValue = 0;
                decimal RainyDay_ClaimValue = 0;

                int Deposit_TargetValue = 0;
                int Deposit_CurrentValue = 0;
                int Deposit_Percentage = 0;

                int Turnover_TargetValue = 0;
                int Turnover_CurrentValue = 0;
                int Turnover_Percentage = 0;

                int Maintainance_TargetValue = 0;
                int Maintainance_CurrentValue = 0;
                int Maintainance_Percentage = 0;

                int MonthBetCount_TargetValue = 0;
                int MonthBetCount_CurrentValue = 0;
                int MonthBetCount_Percentage = 0;

                int RankID = 0;

                if (member != null)
                {
                    RankingController GetPercentageRanking = new RankingController();
                    RankingManager ranking = new RankingManager();

                    var RankUp = GetPercentageRanking.Home_UpRankProgress(member);
                    var RankUpMT = GetPercentageRanking.Home_UpRankMaintainanceProgress(member);

                    Deposit_TargetValue = Convert.ToInt32(RankUp.Deposit_TargetAmt);
                    Deposit_CurrentValue = Convert.ToInt32(RankUp.Deposit_CurrentAmt);
                    Deposit_Percentage = Convert.ToInt32(RankUp.Deposit_Percentage);

                    Turnover_TargetValue = Convert.ToInt32(RankUp.Turnover_TargetAmt);
                    Turnover_CurrentValue = Convert.ToInt32(RankUp.Turnover_CurrentAmt);
                    Turnover_Percentage = Convert.ToInt32(RankUp.Turnover_Percentage);

                    Maintainance_TargetValue = Convert.ToInt32(RankUpMT.LiveRank_TargetValue);
                    Maintainance_CurrentValue = RankUpMT.LiveRank_CurrentValue;
                    Maintainance_Percentage = Convert.ToInt32(RankUpMT.LiveRank_Percentage);

                    MonthBetCount_TargetValue = Convert.ToInt32(RankUp.MonthBetCount_TargetValue);
                    MonthBetCount_CurrentValue = Convert.ToInt32(RankUp.MonthBetCount_CurrentValue);
                    MonthBetCount_Percentage = Convert.ToInt32(RankUp.MonthBetCount_Percentage);

                    RankID = RankUp.RankID ?? 10;

                    var RankingProgrssion = ranking.Get_Member_WishlistProgression(member.ID);
                    var RankingRoyaltyWallet = ranking.Get_Member_RoyaltyWallet(member.ID);
                    if (RankingRoyaltyWallet != null)
                    {
                        WishList_ClaimValue = RankingRoyaltyWallet.WishlistAmt;
                        Bonus_ClaimValue = RankingRoyaltyWallet.ShareholderAmt;
                        RainyDay_ClaimValue = RankingRoyaltyWallet.RainyAmt;
                    }
                    else
                    {
                        WishList_ClaimValue = 0;
                        Bonus_ClaimValue = 0;
                        RainyDay_ClaimValue = 0;
                    }
                }

                ViewData["WishList_ClaimValue"] = WishList_ClaimValue;
                ViewData["Bonus_ClaimValue"] = Bonus_ClaimValue;
                ViewData["RainyDay_ClaimValue"] = RainyDay_ClaimValue;

                ViewData["Deposit_TargetValue"] = Deposit_TargetValue;
                ViewData["Deposit_CurrentValue"] = Deposit_CurrentValue;
                ViewData["Deposit_Percentage"] = Deposit_Percentage;

                ViewData["Turnover_TargetValue"] = Turnover_TargetValue;
                ViewData["Turnover_CurrentValue"] = Turnover_CurrentValue;
                ViewData["Turnover_Percentage"] = Turnover_Percentage;

                ViewData["Maintainance_TargetValue"] = Maintainance_TargetValue;
                ViewData["Maintainance_CurrentValue"] = Maintainance_CurrentValue;
                if (RankID == 10)
                {
                    if (Maintainance_TargetValue == 0)
                        ViewData["Maintainance_Percentage"] = 100;
                    else
                        ViewData["Maintainance_Percentage"] = Maintainance_Percentage;
                }
                else
                    ViewData["Maintainance_Percentage"] = Maintainance_Percentage;

                ViewData["Betting_TargetValue"] = MonthBetCount_TargetValue;
                ViewData["Betting_CurrentValue"] = MonthBetCount_CurrentValue;
                ViewData["Betting_Percentage"] = MonthBetCount_Percentage;
                ViewData["RankID"] = RankID.ToString();
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.Message);
            }

            #endregion RANKIGN DATA DISPLAY AFTER LOGIN AT HOME PAGE

            return PartialView();
        }

        [MemberActionTrace("Member Rank Detail Call")]
        public PartialViewResult MemberRankDetail(Member member)
        {
            RankingManager ranking = new RankingManager();
            List<IConnectix.GameCenter.Ranking.DataModel.Get_Rebate_Perc_ByMemberID_Result> CurrentRank = new List<IConnectix.GameCenter.Ranking.DataModel.Get_Rebate_Perc_ByMemberID_Result>();
            List<IConnectix.GameCenter.Ranking.DataModel.Get_Rebate_Perc_ByMemberID_Result> NextRank = new List<IConnectix.GameCenter.Ranking.DataModel.Get_Rebate_Perc_ByMemberID_Result>();
            try
            {
                CurrentRank = ranking.Get_Rebate_Perc_ByMemberID(member.ID, false);
                NextRank = ranking.Get_Rebate_Perc_ByMemberID(member.ID, true);
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.Message);
            }

            ViewBag.CurrentRank = CurrentRank;
            ViewBag.NextRank = NextRank;
            return PartialView();
        }
    }
}