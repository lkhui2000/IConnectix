using IConnectix.Bonus.Common;
using IConnectix.CommonLibrary.Extensions;

//using IConnectix.GameCenter.Logging;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using SuperKingdom.Helpers;
using SuperKingdom.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class BonusController : LocalizeController
    {
        public IConnectix.Bonus.Front.UI.BonusApplication bonusApplication = new IConnectix.Bonus.Front.UI.BonusApplication();

        public ILogger Logger { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        public struct BonusValidationResult
        {
            public bool? Result { get; set; }

            public string ErrorMsg { get; set; }
        }
        //Submit the Bonus Apply
        public bool ApplyMemberBonus(Member member, BonusViewModel bonusViewModel)
        {
            BonusResult bonusResult = bonusApplication.ApplyMemberBonus(member.ID, member.SiteName, member.CurrencyCode, bonusViewModel.bonusIdApply, bonusViewModel.amountApply, bonusViewModel.walletApply, true);
            if (bonusResult == BonusResult.Success)
                return true;
            else
                return false;
        }

        #region "Transfer Apply Bonus Checking Method Keep For Refer"

        //Method for BonusChecking
        private BonusValidationResult OneAccountOneRunningBonus(int memberID, string walletTo)
        {
            IConnectix.Bonus.Common.BonusResult bonusResult = bonusApplication.OneAccountOneRunningBonus(memberID, walletTo);

            if (bonusResult == BonusResult.Fail)
            {
                return new BonusValidationResult
                {
                    Result = false,
                    ErrorMsg = Views.Bonus.Resources.BonusResource.errorMessage_OneAccountOneRunningBonus
                };
            }

            if (bonusResult == BonusResult.Success)
            {
                return new BonusValidationResult
                {
                    Result = true,
                    ErrorMsg = null
                };
            }

            //return false value when it hit no condition
            return new BonusValidationResult
            {
                Result = false,
                ErrorMsg = Views.Bonus.Resources.BonusResource.errorMessage_SomethingWentWrong
            };
        }

        //Method for BonusChecking
        private BonusValidationResult CheckMinimumAcceptAmount(BonusViewModel bonusViewModel)
        {
            decimal minAcceptAmount = bonusViewModel.BonusList.Find(item => item.ID == bonusViewModel.bonusIdApply).MinAccept;
            if (bonusViewModel.amountApply >= minAcceptAmount)
            {
                return new BonusValidationResult
                {
                    Result = true,
                    ErrorMsg = null
                };
            }

            return new BonusValidationResult
            {
                Result = false,
                ErrorMsg = string.Format(Views.Bonus.Resources.BonusResource.ResourceManager.GetString("errorMessage_MinAcceptAmountBonus"), minAcceptAmount)
            };
        }

        //Method for BonusChecking
        private decimal GetBonusGivingAmount(BonusViewModel bonusViewModel)
        {
            decimal decApplyAmount = bonusViewModel.amountApply;
            decimal decMaxGiving = bonusViewModel.BonusList.Find(item => item.ID == bonusViewModel.bonusIdApply).MaxGiving;
            decimal decGivingRate = bonusViewModel.BonusList.Find(item => item.ID == bonusViewModel.bonusIdApply).GivingRate;

            return bonusApplication.BonusGivingAmount(decApplyAmount, decGivingRate, decMaxGiving);
        }

        [Authorize]
        [HttpGet]
        public JsonResult GivingAmount(decimal? amount, decimal? maxGiving, decimal? givingRate)
        {
            return Json(new { returnResponce = true, returnMessage = bonusApplication.BonusGivingAmount(amount, givingRate, maxGiving) }, JsonRequestBehavior.AllowGet);
        }

        #endregion


        #region "Bonus List PageLoad and PostMethod"
      
        //Claim Member Bonus-PG_H_Bonus.cshtml using
        [HttpPost]
        [Authorize]
        public JsonResult ClaimMemberBonus(Member member, int memberBonusID)
        {
            BonusResult bonusResult = bonusApplication.ClaimMemberBonus(memberBonusID);

            if (bonusResult == BonusResult.Success)
                return Json(new { returnResponce = true, returnMessage = Views.Bonus.Resources.BonusResource.eMessage_ClaimBonusSuccessful });
            else
                return Json(new { returnResponce = false, returnMessage = Views.Bonus.Resources.BonusResource.eMessage_ClaimBonusFailed });
        }

        //Cancel Member Bonus Keep For Refer
        [HttpPost]
        [Authorize]
        public JsonResult cancelMemberBonus(Member member, int memberBonusID)
        {
            BonusResult bonusResult = bonusApplication.CancelMemberBonus(memberBonusID, member.Code);

            if (bonusResult == BonusResult.Success)
                return Json(new { returnResponce = true, returnMessage = Views.Bonus.Resources.BonusResource.eMessage_CancelBonusSuccessful });
            else
                return Json(new { returnResponce = false, returnMessage = Views.Bonus.Resources.BonusResource.eMessage_CancelBonusFailed });
        }

        //Method for Check RunningBonus Exist Deny Wallet FundOut Keep For Refer
        [HttpPost]
        [Authorize]
        public JsonResult CheckRunningBonusExistDenyWalletFundOut(string VendorAccountNameFrom, Member member)
        {
            IConnectix.Bonus.Common.BonusResult bonusResult = bonusApplication.OneAccountOneRunningBonus(member.ID, VendorAccountNameFrom);

            if (bonusResult == BonusResult.Success)
            {
                return Json(true, JsonRequestBehavior.AllowGet);
            }

            return Json(SuperKingdom.Models.Resources.BalanceTransferViewModelResource.Validation_CheckRunningBonusExistDenyWalletFundOut);
        }

        #endregion


        #region "PaymentGateway PageLoad and PostMethod"

        [Authorize]
        public PartialViewResult PG_BonusList(Member member,string transferType,string transferWallet)
        {
            if (transferType != "1" || string.IsNullOrEmpty(transferType))
                return null;
            //Return DataList and Convert
            var BonusDataList = bonusApplication.BonusListing(member.ID, member.SiteName, 
                transferWallet, member.CurrencyCode, CultureHelper.GetCurrentCulture())
                .Select().ToList().ConvertAll(x => new BonusItem()
            {
                ID = (int)x["BonusRuleID"],
                Title = x["Title"].ToString() + " - "+((decimal)x["MaxGiving"]).ToString("#0.00"),
                ControlName = "radio-choice-" + x["BonusRuleID"],
                GivingRate = (decimal)x["GivingRate"],
                MinAccept = (decimal)x["MinAccept"],
                MaxGiving = (decimal)x["MaxGiving"]
            });
            //Add in NO BONUS APPLY
            if (BonusDataList.Count>0)
            BonusDataList.Add(new BonusItem
            {
                ID = 0,
                Title = Views.Bonus.Resources.BonusResource.SelectionItem_No,
                ControlName = "radio-choice-0"
            });

            BonusViewModel bonusModel = new BonusViewModel();
            bonusModel.BonusList = BonusDataList.OrderBy(x => x.ID).ToList();
           
            return PartialView(bonusModel);
        }

        #endregion
    }
}