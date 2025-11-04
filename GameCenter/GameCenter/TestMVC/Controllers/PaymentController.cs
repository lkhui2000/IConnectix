using IConnectix.CommonLibrary.Extensions;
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
    public class PaymentController : LocalizeController
    {

        public PaymentManager PaymentManager { get; set; }


        public PaymentController(PaymentManager paymentManager)
        {
            this.PaymentManager = paymentManager;
        }


        //[HttpGet]
        //public ActionResult Index(Member member)
        //{
        //    var payments = this.PaymentManager.GetPayments(member, true, null, null).Skip(1).Take(5);
        //    return View(payments);
        //}

        [Authorize]
        [HttpGet]
        public ActionResult Deposit(Member member)
        {
            ViewBag.ActionName = "Submit";
            ViewBag.ControllerName = "FundIn";
            ViewBag.Currency = member.Currency;
            ViewBag.Banks = this.PaymentManager.GetAvailableBanks(member, true).ToList().ConvertAll(x => new SelectListItem()
            {
                Value = x.Code,
                Text = x.ToString()
            });

            return View(new DepositViewModel() { Amount = 0 });
        }


        [HttpGet]
        public ActionResult Withdraw(Member member)
        {
            ViewBag.ActionName = "Submit";
            ViewBag.ControllerName = "FundOut";
            ViewBag.Currency = member.Currency;
            ViewBag.MemberBankAccounts = member.MemberBankAccounts.ToList().ConvertAll(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.ToString()
            });
            return View(new WithdrawViewModel() { Amount = 0 });
        }

        

        //[HttpGet]
        //public ActionResult GetFundInPayments(Member member)
        //{
        //    var list = this.PaymentManager.GetPayments(member);
        //    return View(list.ToString());
        //}


    }
}