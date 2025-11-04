using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.Mailling;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.Content;
using IConnectix.GameCenter.DataModels;
using Microsoft.AspNet.Identity;
using SuperKingdom.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class MemberController : LocalizeController
    {
        public ILogger Logger { get; set; }

        public MemberManager MemberManager { get; set; }

        public SiteManager SiteManager { get; set; }

        public PaymentManager PaymentManager { get; set; }

        public ApplicationUserManager UserManager { get; private set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        public IContentComposer ContentComposer { get; set; }

        public MemberController(MemberManager memberManager, SiteManager siteManager, PaymentManager paymentManager, ILogger logger, ApplicationUserManager userManager, ISiteCoordinator siteCoordinator, IContentComposer composer)
        {
            this.MemberManager = memberManager;
            this.SiteManager = siteManager;
            this.PaymentManager = paymentManager;
            this.Logger = logger;
            this.UserManager = userManager;
            this.SiteCoordinator = siteCoordinator;
            this.ContentComposer = composer;
        }

        [Authorize]
        [HttpGet]
        public JsonResult ActiveBankAcc(Member member, int BankID, bool IsActive)
        {
            var bankAccount = (from ci in member.MemberBankAccounts.ToList()
                               where ci.ID == BankID
                               select ci).FirstOrDefault();
            bankAccount.Disabled = IsActive;
            var Result = this.MemberManager.UpdateMemberBankAccount(bankAccount);

            return Json(new { Success = false }, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpGet]
        public JsonResult EmailVerification(Member member)
        {
            // Send an email with this link
            string callbackUrl = "";
            try
            {
                var user = UserManager.FindByName(member.Code);
                if (user.EmailConfirmed && (member.EmailVerified ?? false))
                {
                    return Json(new { Success = false }, JsonRequestBehavior.AllowGet);
                }
                if (user != null)
                {
                    string code = UserManager.GenerateEmailConfirmationToken(user.Id);
                    callbackUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                    var layoutPath = "~/ContentLayouts/ComfirmEmailCN.html";
                    var content = this.ContentComposer.ComposeEmailContent(layoutPath, "ComfirmEmail", new { MemberCode = member.Code, CallBackURL = callbackUrl }, "zh-cn");
                    var result = MailMaster.Instance.MailService.SendMail(content.Subject, content.Details, user.Email);
                    if (!result)
                    {
                        throw new Exception();
                    }
                    //IN CASE ASP.NET DB NOT SAME
                    if (user.Email != member.Email)
                    {
                        var result2 = MailMaster.Instance.MailService.SendMail(content.Subject, content.Details, member.Email);
                        if (!result2)
                        {
                            throw new Exception();
                        }
                    }

                    return Json(new { Success = true }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                ex.LogIt("Send " + member.Email + " Failed : " + callbackUrl);
            }

            return Json(new { Success = false }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult IsValidEmail(string Email)
        {
            var user = this.MemberManager.EmailExists(Email);

            return Json(!user);
        }

        [HttpPost]
        public ActionResult IsValidContactNo(string ContactNo)
        {
            var user = this.MemberManager.contactNoExists(ContactNo);

            return Json(!user);
        }


        #region RANKING AND BALANCE WALL VIEW PAGE ONLY > DETAIL PAGE REFER RANKING CONTROLLER > REVAMP

        public ActionResult Ranking()
        {
            return View();
        }
        [Authorize]
        public ActionResult RankingProgress()
        {
            return View();
        }
        [Authorize]
        public ActionResult RankingProgress2()
        {
            return View();
        }

        #endregion RANKING AND BALANCE WALL VIEW PAGE ONLY > DETAIL PAGE REFER RANKING CONTROLLER > REVAMP

        private void SetupViewBagProfileModel()
        {
            ViewBag.Nations = this.SiteManager.GetNations().ToList().ConvertAll(x => new SelectListItem()
            {
                Value = x.Code,
                Text = x.Name
            });
        }
    }
}