using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class BalanceController : LocalizeController
    {
        public TransferManager TransferManager { get; set; }

        public VendorAccountManager VendorAccountManager { get; set; }

        public IConnectix.Bonus.Front.UI.BonusApplication bonusApplication = new IConnectix.Bonus.Front.UI.BonusApplication();

        public BalanceController(TransferManager transferManager, VendorAccountManager vendorAccountManager)
        {
            this.TransferManager = transferManager;
            this.VendorAccountManager = vendorAccountManager;
        }

        //BALANCE LIST
        [Authorize]
        public async Task<PartialViewResult> List(Member member)
        {
            var balances = member.MemberBalances.GetViewableAccountMemberBalances();
            //Remove Withdrawing
            var OrderVendorWalletCode = new string[] { "HOST", "IBC", "AG", "AGS", "PT", "W88" };

            var u = OrderVendorWalletCode.Union(balances.Select(item => item.VendorAccount.VendorCode));
            var OrderBalances = u.Join(balances, o => o, item => item.VendorAccount.VendorCode, (o, item) => item);

            //Select Host
            decimal totalBalance = 0;
            foreach (var item in balances)
            {
                totalBalance += item.Amount;
            }

            ViewBag.totalBalance = member.CurrencyCode + " " + totalBalance.ToString("#0.00");

            return PartialView(OrderBalances);
        }

        //GET TOTALBALANCE
        [Authorize]
        public PartialViewResult GetAvailableBalance(Member member)
        {
            decimal AvailableBalance = 0;
            try
            {
                var result = member.MemberBalances.Where(x => x.VendorAccountName == "MAIN").SingleOrDefault();
                ViewData["Balance"] = "CNY " + result.Amount.ToString("#0.00");
            }
            catch (Exception ex)
            {
                ViewData["Balance"] = "CNY " + AvailableBalance.ToString("#0.00");
            }
            return PartialView();
        }
    }
}