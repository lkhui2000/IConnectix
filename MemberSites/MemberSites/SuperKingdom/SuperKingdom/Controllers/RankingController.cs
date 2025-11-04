//using IConnectix.GameCenter.Ranking.DataModel;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Ranking;
using IConnectix.GameCenter.Ranking.Repositories;
using SuperKingdom.Models;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class RankingController : LocalizeController
    {
        public ILogger Logger { get; set; }

        // GET: Ranking
        public ActionResult Index()
        {
            return View();
        }

        public PartialViewResult RankingView(Member member)
        {
            if (member == null)
                return PartialView();
            int memberID = member.ID;
            List<IConnectix.GameCenter.Ranking.DataModel.pRank> MemberRank = new List<IConnectix.GameCenter.Ranking.DataModel.pRank>();
            RankingManager r = new RankingManager();
            r.RankingRepository = new RankingRepository();
            try
            {
                IConnectix.GameCenter.Ranking.DataModel.pRank pR = r.GetMember(memberID).pRank;
                if (pR.ID == 1)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank1;
                else if (pR.ID == 2)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank2;
                else if (pR.ID == 3)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank3;
                else if (pR.ID == 4)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank4;
                else if (pR.ID == 5)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank5;
                else if (pR.ID == 6)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank6;
                else if (pR.ID == 7)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank7;
                else if (pR.ID == 8)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank8;
                else if (pR.ID == 9)
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank9;
                else
                    pR.Name = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank10;
                ViewData["RankName"] = pR.Name;
                var RankingModel = new RankingViewModel()
                {
                    ID = pR.ID,
                    Name = Views.Ranking.Resource.Ranking_cshtml.lbl_YouAre + pR.Name,
                    Names = pR.Names,
                };
                ViewData["RankID"] = pR.ID;

                return PartialView(RankingModel);
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.StackTrace);
                ViewData["RankName"] = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank10;
                var RankingModel = new RankingViewModel()
                {
                    ID = 10,
                    Name = Views.Ranking.Resource.Ranking_cshtml.lbl_YouAre + Views.Ranking.Resource.Ranking_cshtml.lbl_Rank10,
                    Names = "",
                };
                ViewData["RankID"] = 10;
                return PartialView(RankingModel);
            }
        }

        [Authorize]
        public PartialViewResult GetRankingView(Member member)
        {
            int memberID = member.ID;
            List<IConnectix.GameCenter.Ranking.DataModel.pRank> MemberRank = new List<IConnectix.GameCenter.Ranking.DataModel.pRank>();
            RankingManager r = new RankingManager();
            r.RankingRepository = new RankingRepository();
            try
            {
                IConnectix.GameCenter.Ranking.DataModel.pRank pR = r.GetMember(memberID).pRank;
                var RankingModel = new RankingViewModel()
                {
                    ID = pR.ID,
                    Name = pR.Name,
                    Names = pR.Names,
                };

                ViewData["RankName"] = Views.Ranking.Resource.Ranking_cshtml.ResourceManager.GetString("lbl_Rank" + RankingModel.ID);
                if (RankingModel.ID == 10)
                    ViewData["RankID"] = "0";
                else
                    ViewData["RankID"] = RankingModel.ID;
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.Message);
                ViewData["RankID"] = "0";
                ViewData["RankName"] = Views.Ranking.Resource.Ranking_cshtml.lbl_Rank10;
            }
            return PartialView();
        }

        [Authorize]
        public ActionResult RankingProgressBarResult(Member member)
        {
            int memberID = member.ID;

            try
            {
                RankingManager r = new RankingManager();
                r.RankingRepository = new RankingRepository();
                var RankUP = r.Get_MemberRankUpByID(memberID);
                var RankingModel = new RankingProgressViewModel()
                {
                    Deposit_CurrentAmt = RankUP.Deposit_CurrentAmt,
                    Deposit_TargetAmt = RankUP.Deposit_TargetAmt,
                    Deposit_LeftAmt = RankUP.Deposit_LeftAmt,
                    Deposit_Percentage = RankUP.Deposit_Percentage,
                    Turnover_CurrentAmt = RankUP.Turnover_CurrentAmt,
                    Turnover_TargetAmt = RankUP.Turnover_TargetAmt,
                    Turnover_LeftAmt = RankUP.Turnover_LeftAmt,
                    Turnover_Percentage = RankUP.Turnover_Percentage,
                    LiveRank_CurrentValue = RankUP.LiveRank_CurrentValue,
                    LiveRank_TargetValue = RankUP.LiveRank_TargetValue,
                    LiveRank_LeftValue = RankUP.LiveRank_LeftValue,
                    LiveRank_Percentage = RankUP.LiveRank_Percentage,
                    WeekBetCount_CurrentValue = RankUP.WeekBetCount_CurrentValue,
                    WeekBetCount_TargetValue = RankUP.WeekBetCount_TargetValue,
                    WeekBetCount_LeftValue = RankUP.WeekBetCount_LeftValue,
                    WeekBetCount_Percentage = RankUP.WeekBetCount_Percentage,
                    MonthBetCount_CurrentValue = RankUP.MonthBetCount_CurrentValue,
                    MonthBetCount_TargetValue = RankUP.MonthBetCount_TargetValue,
                    MonthBetCount_LeftValue = RankUP.MonthBetCount_LeftValue,
                    MonthBetCount_Percentage = RankUP.MonthBetCount_Percentage,
                    IsRankEnableMonthBetCount = RankUP.IsRankEnableMonthBetCount,
                    RankID = RankUP.RankID
                };
                return PartialView(RankingModel);
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.Message);
                var RankingModel = new RankingProgressViewModel()
                {
                    Deposit_CurrentAmt = 0,
                    Deposit_TargetAmt = 0,
                    Deposit_LeftAmt = 0,
                    Deposit_Percentage = 0,
                    Turnover_CurrentAmt = 0,
                    Turnover_TargetAmt = 0,
                    Turnover_LeftAmt = 0,
                    Turnover_Percentage = 0,
                    LiveRank_CurrentValue = 0,
                    LiveRank_TargetValue = 0,
                    LiveRank_LeftValue = 0,
                    LiveRank_Percentage = 0,
                    WeekBetCount_CurrentValue = 0,
                    WeekBetCount_TargetValue = 0,
                    WeekBetCount_LeftValue = 0,
                    WeekBetCount_Percentage = 0,
                    MonthBetCount_CurrentValue = 0,
                    MonthBetCount_TargetValue = 0,
                    MonthBetCount_LeftValue = 0,
                    MonthBetCount_Percentage = 0,
                    IsRankEnableMonthBetCount = 0,
                };

                return PartialView(RankingModel);
            }
        }

        [Authorize]
        public ActionResult RankingProgressBarResult2(Member member)
        {
            int memberID = member.ID;

            List<IConnectix.GameCenter.Ranking.DataModel.pRank> MemberRank = new List<IConnectix.GameCenter.Ranking.DataModel.pRank>();
            RankingManager r = new RankingManager();
            r.RankingRepository = new RankingRepository();

            try
            {
                var RankUpMT = r.Get_MemberRankMTByID(memberID);
                var RankingModel = new RankingProgress2ViewModel()
                {
                    Deposit_CurrentAmt = RankUpMT.Deposit_CurrentAmt,
                    Deposit_TargetAmt = RankUpMT.Deposit_TargetAmt,
                    Deposit_LeftAmt = RankUpMT.Deposit_LeftAmt,
                    Deposit_Percentage = RankUpMT.Deposit_Percentage,
                    Turnover_CurrentAmt = RankUpMT.Turnover_CurrentAmt,
                    Turnover_TargetAmt = RankUpMT.Turnover_TargetAmt,
                    Turnover_LeftAmt = RankUpMT.Turnover_LeftAmt,
                    Turnover_Percentage = RankUpMT.Turnover_Percentage,
                    LiveRank_CurrentValue = RankUpMT.LiveRank_CurrentValue,
                    LiveRank_TargetValue = RankUpMT.LiveRank_TargetValue,
                    LiveRank_LeftValue = RankUpMT.LiveRank_LeftValue,
                    LiveRank_Percentage = RankUpMT.LiveRank_Percentage,
                    RankID = RankUpMT.RankID
                };
                return PartialView(RankingModel);
            }
            catch (Exception ex)
            {
                var RankingModel = new RankingProgress2ViewModel()
                {
                    Deposit_CurrentAmt = 0,
                    Deposit_TargetAmt = 0,
                    Deposit_LeftAmt = 0,
                    Deposit_Percentage = 0,
                    Turnover_CurrentAmt = 0,
                    Turnover_TargetAmt = 0,
                    Turnover_LeftAmt = 0,
                    Turnover_Percentage = 0,
                    LiveRank_CurrentValue = 0,
                    LiveRank_TargetValue = 0,
                    LiveRank_LeftValue = 0,
                    LiveRank_Percentage = 0
                };
                return PartialView(RankingModel);
            }
        }

        public ActionResult RankingGuide(Member member)
        {
            return View();
        }

        [Authorize]
        public ActionResult RankingRebateNow(Member member)
        {
            RankingManager ranking = new RankingManager();
            RankingController GetPercentageRanking = new RankingController();
            var RankingRoyaltyWallet = ranking.Get_Member_RoyaltyWallet(member.ID);
            var RankID = ranking.GetMember(member.ID).RankID;
            ViewData["RankID"]=RankID;
            if (RankingRoyaltyWallet != null)
            {
                ViewData["WishList_ClaimValue"] = Convert.ToInt32(RankingRoyaltyWallet.WishlistAmt);
                ViewData["Bonus_ClaimValue"] = RankingRoyaltyWallet.ShareholderAmt.ToString("#0.00");
                ViewData["RainyDay_ClaimValue"] = RankingRoyaltyWallet.RainyAmt.ToString("#0.00");
            }
            else
            {
                ViewData["WishList_ClaimValue"] = 0;
                ViewData["Bonus_ClaimValue"] = 0;
                ViewData["RainyDay_ClaimValue"] = 0;
            }
            List<IConnectix.GameCenter.Ranking.DataModel.Get_Rebate_Perc_ByMemberID_Result> CurrentRank = ranking.Get_Rebate_Perc_ByMemberID(member.ID, false);
            ViewBag.CurrentRank = CurrentRank;
            return View();
        }


        public PartialViewResult RankingMenuTab(Member member)
        {
            if (member != null) { 
                int memberID = member.ID;
                List<IConnectix.GameCenter.Ranking.DataModel.pRank> MemberRank = new List<IConnectix.GameCenter.Ranking.DataModel.pRank>();
                RankingManager r = new RankingManager();
                r.RankingRepository = new RankingRepository();
                try
                {
                    IConnectix.GameCenter.Ranking.DataModel.pRank pR = r.GetMember(memberID).pRank;
                    var RankingModel = new RankingViewModel()
                    {
                        ID = pR.ID,
                        Name = pR.Name,
                        Names = pR.Names,
                    };

                   if (RankingModel.ID == 10)
                        ViewData["RankID"] = "0";
                    else
                        ViewData["RankID"] = RankingModel.ID;
                }
                catch (Exception ex)
                {
                    ex.LogIt(ex.Message);
                    ViewData["RankID"] = "0";
                }
            }
            return PartialView();
        }

        public RankingProgressViewModel Home_UpRankProgress(Member member)
        {
            int memberID = member.ID;
            int TotalPercentage = 0;
            try
            {
                RankingManager r = new RankingManager();
                r.RankingRepository = new RankingRepository();
                var RankUP = r.Get_MemberRankUpByID(memberID);
                var RankingModel = new RankingProgressViewModel()
                {
                    Deposit_CurrentAmt = RankUP.Deposit_CurrentAmt,
                    Deposit_TargetAmt = RankUP.Deposit_TargetAmt,
                    Deposit_LeftAmt = RankUP.Deposit_LeftAmt,
                    Deposit_Percentage = RankUP.Deposit_Percentage,
                    Turnover_CurrentAmt = RankUP.Turnover_CurrentAmt,
                    Turnover_TargetAmt = RankUP.Turnover_TargetAmt,
                    Turnover_LeftAmt = RankUP.Turnover_LeftAmt,
                    Turnover_Percentage = RankUP.Turnover_Percentage,
                    LiveRank_CurrentValue = RankUP.LiveRank_CurrentValue,
                    LiveRank_TargetValue = RankUP.LiveRank_TargetValue,
                    LiveRank_LeftValue = RankUP.LiveRank_LeftValue,
                    LiveRank_Percentage = RankUP.LiveRank_Percentage,
                    WeekBetCount_CurrentValue = RankUP.WeekBetCount_CurrentValue,
                    WeekBetCount_TargetValue = RankUP.WeekBetCount_TargetValue,
                    WeekBetCount_LeftValue = RankUP.WeekBetCount_LeftValue,
                    WeekBetCount_Percentage = RankUP.WeekBetCount_Percentage,
                    MonthBetCount_CurrentValue = RankUP.MonthBetCount_CurrentValue,
                    MonthBetCount_TargetValue = RankUP.MonthBetCount_TargetValue,
                    MonthBetCount_LeftValue = RankUP.MonthBetCount_LeftValue,
                    MonthBetCount_Percentage = RankUP.MonthBetCount_Percentage,
                    IsRankEnableMonthBetCount = RankUP.IsRankEnableMonthBetCount,
                };
                return RankingModel;
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.ToString());
                var RankingModel = new RankingProgressViewModel()
                {
                    Deposit_CurrentAmt = 0,
                    Deposit_TargetAmt = 0,
                    Deposit_LeftAmt = 0,
                    Deposit_Percentage = 0,
                    Turnover_CurrentAmt = 0,
                    Turnover_TargetAmt = 0,
                    Turnover_LeftAmt = 0,
                    Turnover_Percentage = 0,
                    LiveRank_CurrentValue = 0,
                    LiveRank_TargetValue = 0,
                    LiveRank_LeftValue = 0,
                    LiveRank_Percentage = 0,
                    WeekBetCount_CurrentValue = 0,
                    WeekBetCount_TargetValue = 0,
                    WeekBetCount_LeftValue = 0,
                    WeekBetCount_Percentage = 0,
                    MonthBetCount_CurrentValue = 0,
                    MonthBetCount_TargetValue = 0,
                    MonthBetCount_LeftValue = 0,
                    MonthBetCount_Percentage = 0,
                    IsRankEnableMonthBetCount = 0,
                };
                return RankingModel;
            }
        }

        public RankingProgress2ViewModel Home_UpRankMaintainanceProgress(Member member)
        {
            int memberID = member.ID;
            List<IConnectix.GameCenter.Ranking.DataModel.pRank> MemberRank = new List<IConnectix.GameCenter.Ranking.DataModel.pRank>();
            RankingManager r = new RankingManager();
            r.RankingRepository = new RankingRepository();

            try
            {
                var RankUpMT = r.Get_MemberRankMTByID(memberID);

                var RankingModel = new RankingProgress2ViewModel()
                {
                    Deposit_CurrentAmt = RankUpMT.Deposit_CurrentAmt,
                    Deposit_TargetAmt = RankUpMT.Deposit_TargetAmt,
                    Deposit_LeftAmt = RankUpMT.Deposit_LeftAmt,
                    Deposit_Percentage = RankUpMT.Deposit_Percentage,
                    Turnover_CurrentAmt = RankUpMT.Turnover_CurrentAmt,
                    Turnover_TargetAmt = RankUpMT.Turnover_TargetAmt,
                    Turnover_LeftAmt = RankUpMT.Turnover_LeftAmt,
                    Turnover_Percentage = RankUpMT.Turnover_Percentage,
                    LiveRank_CurrentValue = RankUpMT.LiveRank_CurrentValue,
                    LiveRank_TargetValue = RankUpMT.LiveRank_TargetValue,
                    LiveRank_LeftValue = RankUpMT.LiveRank_LeftValue,
                    LiveRank_Percentage = RankUpMT.LiveRank_Percentage,
                };

                return RankingModel;
            }
            catch (Exception ex)
            {
                var RankingModel = new RankingProgress2ViewModel()
                {
                    Deposit_CurrentAmt = 0,
                    Deposit_TargetAmt = 0,
                    Deposit_LeftAmt = 0,
                    Deposit_Percentage = 0,
                    Turnover_CurrentAmt = 0,
                    Turnover_TargetAmt = 0,
                    Turnover_LeftAmt = 0,
                    Turnover_Percentage = 0,
                    LiveRank_CurrentValue = 0,
                    LiveRank_TargetValue = 0,
                    LiveRank_LeftValue = 0,
                    LiveRank_Percentage = 0
                };
                return RankingModel;
            }
        }
    }
}