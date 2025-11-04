using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TestMVC.Models;

namespace TestMVC.Controllers
{
    public class BalanceController : LocalizeController
    {
        public TransferManager TransferManager { get; set; }
        public BalanceController(TransferManager transferManager)
        {
            this.TransferManager = transferManager;
        }


        [Authorize]
        public ActionResult List(Member member)
        {
            var balances = member.MemberBalances.GetViewableAccountMemberBalances();
            return View(balances);
        }


        [HttpPost]
        public JsonResult GetLatestBalances(Member member)
        {
            var result = this.TransferManager.GetTransferableAccountMemberBalances(member, true);
            if (!result.Success)
                return Json(new BalanceListResultViewModel()
                {
                    Success = false,
                    Message = "Failed to get latest balance!"
                });

            return Json(new BalanceListResultViewModel()
            {
                Success = true,
                Message = string.Empty,
                Balances = result.Return.ToList().ConvertAll(x => new BalanceViewModel()
                {
                    Balance = x.Amount,
                    CurrencyCode = x.CurrencyCode,
                    VendorAccountName = x.VendorAccountName,
                    VendorAccountSiteMappingName = Resources.VendorAccountNameSiteMappingResource.ResourceManager.GetString(x.VendorAccountName)
                })
            });
            
        }


        [Authorize]
        [HttpPost]
        public JsonResult GetLatestBalance(Member member, VendorAccount account)
        {
            var result = this.TransferManager.GetMemberAccountBalance(member, account, true);

            if (!result.Success) return Json(new BalanceListResultViewModel()
            {
                Success = false,
                Message = "Failed to get latest balance!"
            });

            var x = result.Return;

            return Json(new BalanceListResultViewModel()
            {
                Success = true,
                Message = string.Empty,
                Balances = new List<BalanceViewModel>(){
                    new BalanceViewModel(){
                        Balance = x.Amount,
                        CurrencyCode = x.CurrencyCode,
                        VendorAccountName = x.VendorAccountName,
                        VendorAccountSiteMappingName = Resources.VendorAccountNameSiteMappingResource.ResourceManager.GetString(x.VendorAccountName)
                    }
                }
            });
        }
    }
}