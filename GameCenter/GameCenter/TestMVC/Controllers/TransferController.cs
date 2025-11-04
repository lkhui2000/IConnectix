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
    public class TransferController : LocalizeController
    {
        public TransferManager TransferManager { get; set; }

        public VendorAccountManager VendorAccountManager { get; set; }

        public TransferController(TransferManager transferManager, VendorAccountManager VendorAccountManager)
        {
            this.TransferManager = transferManager;
            this.VendorAccountManager = VendorAccountManager;
        }

        [Authorize]
        [HttpGet]
        public ActionResult BalanceTransfer(Member member)
        {
            SetupViewBagBalances(member);

            return View(new BalanceTransferViewModel());
        }

        [Authorize]
        [HttpPost]
        public ActionResult BalanceTransfer(BalanceTransferViewModel model, Member member, VendorAccount vendorAccountNameFrom, VendorAccount VendorAccountNameTo, decimal amount)
        {
            if(this.ModelState.IsValid){
                var result = this.TransferManager.Transfer(member, vendorAccountNameFrom, VendorAccountNameTo, amount);
                if (result.Success)
                    return RedirectToAction("Index");
            }

            SetupViewBagBalances(member);
            return View(model);
        }

        private void SetupViewBagBalances(Member member)
        {
            var balances = member.MemberBalances.GetTransferableAccountMemberBalances();
            var result = this.TransferManager.GetTransferableAccountMemberBalances(member, true);

            if (result.Success)
                balances = result.Return;

            ViewBag.Balances = balances.ToList().ConvertAll(x => new BalanceViewModel()
            {
                Balance = x.Amount,
                CurrencyCode = x.CurrencyCode,
                VendorAccountName = x.VendorAccountName,
                VendorAccountSiteMappingName = Resources.VendorAccountNameSiteMappingResource.ResourceManager.GetString(x.VendorAccountName)
            }); 
        }


        public ActionResult Index()
        {
            return View();
        }
    }
}