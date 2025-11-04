using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TestMVC.Models;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.MVC;

namespace TestMVC.Controllers
{
    public class BankAccountController : LocalizeController
    {
        public SiteManager SiteManager { get; set; }

        public MemberManager MemberManager { get; set; }
        public BankAccountController(SiteManager siteManager, MemberManager memberManager)
        {
            this.SiteManager = siteManager;
            this.MemberManager = memberManager;
        }

        [HttpGet]
        public ActionResult List(Member member)
        {
            return View(member.MemberBankAccounts);
        }

        [HttpGet]
        public ActionResult Create(Member member)
        {
            var bankAccount = new BankAccountViewModel() { 
                 
            };
            ViewBag.Banks = this.SiteManager.GetBanks(member.CurrencyCode).ToList().ConvertAll(x => new SelectListItem() { Value = x.Code, Text = x.GetCultureName() });
            return View(bankAccount);
        }

        [HttpPost]
        public ActionResult Create(Member member, BankAccountViewModel bankAccount)
        {
            var memberBankAccount = new MemberBankAccount()
            {
                AccountNumber = bankAccount.BankAccountNumber,
                AccountName = bankAccount.BankAccountName,
                CurrencyCode = member.CurrencyCode,
                BankCode = bankAccount.BankCode,
                MemberID = member.ID
            };
            this.MemberManager.CreateMemberBankAccount(memberBankAccount);
            return RedirectToAction("List");
        }

    }
}