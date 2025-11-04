using IConnectix.CommonLibrary.Mailling;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.Content;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.PaymentGateway;
using IConnectix.GameCenter.PaymentGateway.FundOutCheckers;
//using IConnectix.GameCenter.Ranking.DataModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class SiteMessageController : LocalizeController
    {
        public IMessageManager MessageManager { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        //public IContentComposer ContentComposer { get; set; }

        public EligibleStakesChecker Checker { get; set; }


        //public IOfflineDepositManager OfflineManager { get; set; }

        

        public PaymentManager PM { get; set; } 

        public SiteManager SiteManager { get; set; }
        public SiteMessageController(IMessageManager messageManager, ISiteCoordinator siteCoordinator, PaymentManager pm, EligibleStakesChecker checker/*, IOfflineDepositManager offlineManager*/)
        {
            this.MessageManager = messageManager;
            this.SiteCoordinator = siteCoordinator;
            this.PM = pm;
            //this.ContentComposer = composer;
            this.Checker = checker;
            //this.OfflineManager = offlineManager;
        }

        [HttpGet]
        public ActionResult Messages(Member member, int pageIndex = 1, int pageSize=10)
        {
            //CallVendorsForBalanceUpdateAsync();

            this.PM.CancelFundOutPayment(71);

            var culture = this.SiteCoordinator.GetCurrenctCulture();
            int totalPage = 0;
            var messages = this.MessageManager.GetSiteMessages(member, culture, out totalPage, pageSize, pageIndex);
            return View(new Tuple<int, int, int, IEnumerable<SiteMessage>>(pageSize, totalPage, pageIndex, messages));
        }

        public ActionResult Message(Member member, Int64 id)
        {
            this.PM.CancelFundOutPayment(71);
            var culture = this.SiteCoordinator.GetCurrenctCulture();
            var message = this.MessageManager.GetSiteMessage(id);
            return View(message);
        }

        private async void CallVendorsForBalanceUpdateAsync()
        {
            await Task.WhenAll(new int[] { 1, 5, 2, 3, 4 }.ToList().ConvertAll(x =>
            {
                return Task.Run(() =>
                {
                    Thread.Sleep(3000);
                });
            }));
        }

        public ActionResult MemberMessages(Member member, int pageIndex = 1, int pageSize=10)
        {
            int totalPage = 0;
            var messages = this.MessageManager.GetFlattenMemberMessages(member, out totalPage, pageSize, pageIndex);
            return View(new Tuple<int, int, int, IEnumerable<MemberMessage>>(pageSize, totalPage, pageIndex, messages));
        }

        public ActionResult ShowTemplate(Member member, string name)
        {
            //this.RecordIP("Hello");
            //var layoutPath = "~/ContentLayouts/RegistrationCN.html";

            //var content = this.ContentComposer.ComposeEmailContent(layoutPath, "RegisatrationSuccess", new { MemberCode = "AhKow", TempPassword = "XXXXXXXXXXXXXX", DepositID = "99999999999" }, "en-us");

            //MailMaster.Instance.MailService.SendMail(content.Subject, content.Details, "kenthou1988@gmail.com");
            //return View(content);

            //this.Checker.CheckValidation(member, null, new FundOutSubmission() { Amount = 100, TransactionTime = DateTime.Now, Currency="CNY", BankCode="ABC" });

            //var opts = this.OfflineManager.GetOfflineDepositMethodOptions();
            //var banks = this.OfflineManager.GetAvailableOfflineBanks(member.CurrencyCode);
            //this.OfflineManager.SaveOfflineDeposit(member, opts.FirstOrDefault().Code, banks.FirstOrDefault().Code, "BBBBBBBBBBBBBBBBBBBBBBBBBBB", "NNNNNNNNNNNNNNNNNNNN", "RRRRRRRRRRRR", 1000, DateTime.Now, "REMMMMMMMMMMMMM", this.HttpContext.ApplicationInstance.Context);


            return View();
        }

        



    }
}