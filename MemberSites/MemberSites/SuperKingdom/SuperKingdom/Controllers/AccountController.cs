using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.Mailling;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.Content;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Extensions;
//using IConnectix.GameCenter.Security.MVC;
using IConnectix.GameCenter.Traces.MVC;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using SuperKingdom.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    [Authorize]
    public partial class AccountController : LocalizeController
    {
        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager, MemberManager memberManager, SiteManager siteManager, TransferManager transferManager, ILogger logger, IMessageManager messageManager, ISiteCoordinator siteCoordinator, IContentComposer composer)
        {
            UserManager = userManager;
            SignInManager = signInManager;
            MemberManager = memberManager;
            SiteManager = siteManager;
            TransferManager = transferManager;
            MessageManager = messageManager;
            SiteCoordinator = siteCoordinator;
            ContentComposer = composer;
        }

        public ILogger Logger { get; set; }

        public TransferManager TransferManager { get; private set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        public IContentComposer ContentComposer { get; set; }

        public SiteManager SiteManager { get; private set; }

        public MemberManager MemberManager { get; private set; }

        public ApplicationUserManager UserManager { get; private set; }

        public ApplicationSignInManager SignInManager { get; private set; }

        public IMessageManager MessageManager { get; set; }

        //
        // GET: /Account/Login
        [AllowAnonymous]
        public PartialViewResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!string.IsNullOrEmpty(returnUrl))
            {
                TempData["LoginErrorModel"] = Views.Account.Resources.Login_cshtml.errorMessage_SessionLogout;
            }
            return PartialView();
        }

        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                TempData["LoginErrorModel"] = Views.Account.Resources.Login_cshtml.errorMessage_InvalidLogin;
                ViewBag.returnUrl = "/";

                return RedirectToAction("Logout", "Account");
                //return RedirectToLocal(returnUrl);
            }

            // This doesn't count login failures towards account lockout
            // To enable password failures to trigger account lockout, change to shouldLockout: true
            var result = await SignInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, shouldLockout: false);
            switch (result)
            {
                case SignInStatus.Success:
                    {
                        var member = this.MemberManager.GetMember(model.UserName);
                        if (member == null)
                        {
                            ModelState.AddModelError("LoginErrorModel", Views.Account.Resources.Login_cshtml.errorMessage_InvalidLogin);
                            TempData["LoginErrorModel"] = Views.Account.Resources.Login_cshtml.errorMessage_InvalidLogin;
                            ViewBag.returnUrl = "/";
                            return RedirectToAction("Logout", "Account");
                        }
                        member.Password = model.Password;
                        this.MemberManager.UpdateMember(member);
                        //this.TransferManager.GetTransferableAccountMemberBalances(member, true);
                        await this.TransferManager.GetTransferableAccountMemberBalancesAsync(member, true);
                        this.RecordLoginIP(member.ID);
                        //this.Resolver.GetService<MemberMultipleLoginPreventerFilter>().RegisterLoginSession(new MemberSessionObject
                        //{
                        //    MemberId = member.ID,
                        //    MemberCode = member.Code,
                        //    SessionId = HttpContext.Session.SessionID,
                        //    SiteName = member.SiteName,
                        //});
                        return RedirectToLocal(returnUrl);
                    }

                case SignInStatus.LockedOut:
                    return View("Lockout");

                case SignInStatus.RequiresVerification:
                    return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });

                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("LoginErrorModel", Views.Account.Resources.Login_cshtml.errorMessage_InvalidLogin);
                    TempData["LoginErrorModel"] = Views.Account.Resources.Login_cshtml.errorMessage_InvalidLogin;
                    ViewBag.returnUrl = "/";
                    //RETURN TO MOBILE VIEW LOGIN PAGE WHEN FAIL LOGIN
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        if (returnUrl == "/Account/Login/M")
                        {
                            ViewBag.returnUrl = "/Account/Login";
                            return Redirect("/Account/Login");
                        }
                    }
                    return RedirectToLocal(returnUrl);
            }
        }

        //
        // GET: /Account/VerifyCode
        [AllowAnonymous]
        public async Task<ActionResult> VerifyCode(string provider, string returnUrl, bool rememberMe)
        {
            // Require that the user has already logged in via username/password or external login
            if (!await SignInManager.HasBeenVerifiedAsync())
            {
                return View("Error");
            }
            var user = await UserManager.FindByIdAsync(await SignInManager.GetVerifiedUserIdAsync());
            if (user != null)
            {
                var code = await UserManager.GenerateTwoFactorTokenAsync(user.Id, provider);
            }
            return View(new VerifyCodeViewModel { Provider = provider, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/VerifyCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> VerifyCode(VerifyCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // The following code protects for brute force attacks against the two factor codes.
            // If a user enters incorrect codes for a specified amount of time then the user account
            // will be locked out for a specified amount of time.
            // You can configure the account lockout settings in IdentityConfig
            var result = await SignInManager.TwoFactorSignInAsync(model.Provider, model.Code, isPersistent: model.RememberMe, rememberBrowser: model.RememberBrowser);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(model.ReturnUrl);

                case SignInStatus.LockedOut:
                    return View("Lockout");

                case SignInStatus.Failure:
                default:
                    ModelState.AddModelError("", "Invalid code.");
                    return View(model);
            }
        }

        //
        // GET: /Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            if (Request.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            SetupViewBagRegisterModel();
            var modal = new RegisterViewModel();
            if (Session["AffSiteCode"] != null)
                modal.AffiliateCode = Session["AffSiteCode"].ToString();
            return View(modal);
        }

        //
        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [MemberActionTrace("Register New Member")]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            SetupViewBagRegisterModel();
            if (!string.IsNullOrEmpty(model.AffiliateCode))
            {
                if (model.AffiliateCode.Length != 7)
                {
                    TempData["UpdateResult"] = "代码不正确";
                    return RedirectToAction("Register", "Account");
                }
                if (model.AffiliateCode.Substring(0, 2).ToLower() != "hc")
                {
                    TempData["UpdateResult"] = "代码不正确";
                    return RedirectToAction("Register", "Account");
                }
                string Last5Digit = model.AffiliateCode.Substring(model.AffiliateCode.Length - 5);
                if (!Last5Digit.All(c => c >= '0' && c <= '9'))
                {
                    TempData["UpdateResult"] = "代码不正确";
                    return RedirectToAction("Register", "Account");
                }
            }
            this.TraceMemberAction("Begin Register");
            if (ModelState.IsValid)
            {
                try
                {
                    // GameCenter : Fillup Member object here
                    var member = new Member()
                    {
                        Code = model.UserName,
                        FullName = model.FullName,
                        CreatedBy = string.Empty,
                        CreatedDate = DateTime.Now,
                        Email = model.Email,
                        CurrencyCode = "CNY",
                        AffiliateCode = model.AffiliateCode,
                        NewRegisteredPromotionCode = model.Promocode,
                        WeChat = model.WechatID,
                        ContactNumber = model.ContactNumber,
                        Password = model.Password
                    };

                    var user = new ApplicationUser { UserName = model.UserName, Email = model.Email };
                    var result = await UserManager.CreateAsync(user, model.Password, member);
                    if (result.Succeeded)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        this.TraceMemberAction("Success Register:" + model.UserName);
                        // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                        var loginedMember = this.MemberManager.GetMember(model.UserName);
                        //this.TransferManager.GetTransferableAccountMemberBalances(loginedMember, true);
                        await this.TransferManager.GetTransferableAccountMemberBalancesAsync(loginedMember, true);

                        //Send Success Email
                        var layoutPath = "~/ContentLayouts/RegistrationCN.html";
                        var content = this.ContentComposer.ComposeEmailContent(layoutPath, "RegisatrationSuccess", new { MemberCode = model.UserName, }, "zh-cn");
                        MailMaster.Instance.MailService.SendMail(content.Subject, content.Details, model.Email);

                        this.RecordRegisteredIP(loginedMember.ID);

                        if (Request.Browser.IsMobileDevice)
                            return RedirectToAction("Index", "Home");
                        else
                            return Redirect("/");
                    }
                    else
                    {
                        this.TraceMemberAction("Fail Register:" + model.UserName);
                        foreach (var res in result.Errors)
                            TempData["UpdateResult"] += res + "</br>";
                    }
                }
                catch (Exception ex)
                {
                    this.Logger.LogError(ex, "Member Registration error.");
                    return RedirectToAction("Index", "Error");
                }
            }

            //Hit Issues When Return Model, Need To Futher Handle This Part
            //return View(model);
            return RedirectToAction("Register", "Account");
        }

        private void SetupViewBagRegisterModel()
        {
            //ViewBag.Languages = this.SiteManager.GetLanguages();
            //ViewBag.Currencies = this.SiteManager.GetCurrencies();//.ToArray().Select(x => x.Name);
            //ViewBag.Nations = this.SiteManager.GetNations();

            //ViewBag.Languages = this.SiteManager.GetLanguages().ToList().ConvertAll(x => new SelectListItem()
            //{
            //    Value = x.Code,
            //    Text = x.GetCultureName()
            //});

            ViewBag.Currencies = this.SiteManager.GetCurrencies().ToList().ConvertAll(x => new SelectListItem()
            {
                Value = x.Code,
                Text = x.GetCultureName()
            });

            ViewBag.Nations = this.SiteManager.GetNations().ToList().ConvertAll(x => new SelectListItem()
            {
                Value = x.Code,
                Text = x.Name
            });

            List<SelectListItem> GenderList = new List<SelectListItem>();
            GenderList.Add(new SelectListItem() { Value = "1", Text = "男" });
            GenderList.Add(new SelectListItem() { Value = "0", Text = "女" });

            //ViewBag.Gender = GenderList.ToList().ConvertAll(x => new SelectListItem()
            //{
            //    Value = x.Value,
            //    Text = x.Text
            //});

            //List<SelectListItem> ChatList = new List<SelectListItem>();
            //ChatList.Add(new SelectListItem() { Value = "1", Text = "微信" });
            //ChatList.Add(new SelectListItem() { Value = "0", Text = "QQ" });

            //ViewBag.ChatList = ChatList.ToList().ConvertAll(x => new SelectListItem()
            //{
            //    Value = x.Value,
            //    Text = x.Text
            //});
        }

        //
        // GET: /Account/ConfirmEmail
        [AllowAnonymous]
        public async Task<ActionResult> ConfirmEmail(Member member, string userId, string code)
        {
            string resultMsg = "Error";
            if (userId == null || code == null)
            {
                return View(resultMsg);
            }
            if (member != null)
            {
                member.EmailVerified = true;
                var result2 = this.MemberManager.UpdateMember(member);
                var result = await UserManager.ConfirmEmailAsync(userId, code);
                if (result2.Success)
                    resultMsg = "ConfirmEmail";
            }
            else
            {
                member.EmailVerified = true;
                var user = UserManager.FindById(userId);
                Member member2 = this.MemberManager.GetMember(user.UserName);
                var result2 = this.MemberManager.UpdateMember(member2);
                var result = await UserManager.ConfirmEmailAsync(userId, code);
                if (result2.Success)
                    resultMsg = "ConfirmEmail";
            }
            return View(resultMsg);
        }

        [AllowAnonymous]
        public ActionResult AdminForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AdminForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    return RedirectToAction("ForgotPasswordConfirmation");
                }

                string code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                var layoutPath = "~/ContentLayouts/ChangePwdCN.html";
                var content = this.ContentComposer.ComposeEmailContent(layoutPath, "ForgotPassword", new { MemberCode = user.UserName, CallBackURL = callbackUrl }, "zh-cn");
                MailMaster.Instance.MailService.SendMail(content.Subject, content.Details, AppSettings.AdminForgotPasswordEmail);
                return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            return View(model);
        }

        //
        // GET: /Account/ForgotPassword
        [AllowAnonymous]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        //
        // POST: /Account/ForgotPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [MemberActionTrace("Member Rank Detail Call")]
        public async Task<ActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            NLog.Logger KDPLog = NLog.LogManager.GetLogger("KDPLog");
            Guid a = Guid.NewGuid();

            if (ModelState.IsValid)
            {
                //Find member in GameCenter DB by Email
                var member = this.MemberManager.GetMember(null, null, model.Email);
                if (member == null)
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    TempData["Result"] = SuperKingdom.Models.Resources.ForgotPasswordViewModelResource.EmailNotExists;
                    return RedirectToAction("ForgotPassword", "Account");
                }

                //Find member in MemberIdentity DB by GameCenter DB username
                var user = await UserManager.FindByNameAsync(member.Code);
                if (user == null)
                {
                    // Don't reveal that the user does not exist or is not confirmed
                    TempData["Result"] = SuperKingdom.Models.Resources.ForgotPasswordViewModelResource.EmailNotExists;
                    return RedirectToAction("ForgotPassword", "Account");
                }

                // For more information on how to enable account confirmation and password reset please visit http://go.microsoft.com/fwlink/?LinkID=320771
                // Send an email with this link
                string code = await UserManager.GeneratePasswordResetTokenAsync(user.Id);
                var callbackUrl = Url.Action("ResetPassword", "Account", new { userId = user.Id, code = code }, protocol: Request.Url.Scheme);
                //await UserManager.SendEmailAsync(user.Id, "Reset Password", "Please reset your password by clicking <a href=\"" + callbackUrl + "\">here</a>");
                var layoutPath = "~/ContentLayouts/ChangePwdCN.html";
                var content = this.ContentComposer.ComposeEmailContent(layoutPath, "ForgotPassword", new { MemberCode = user.UserName, CallBackURL = callbackUrl }, "zh-cn");

                try
                {
                    var result = MailMaster.Instance.MailService.SendMail(content.Subject, content.Details, member.Email);
                    //MemberActionTraceFilterAttributeExtension.TraceMemberAction(controller, "Forgot Password Send " + member.Email + " : " + callbackUrl);
                    if (!result)
                    {
                        KDPLog.Error("Email Send Failed.--->" + a + model.Email + "--->" + callbackUrl);
                        throw new Exception();
                    }
                }
                catch (Exception ex)
                {
                    ex.LogIt("Forgot Password", "Send " + member.Email + " : " + callbackUrl);
                }

                return RedirectToAction("ForgotPasswordConfirmation", "Account");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/ForgotPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        // GET: /Account/ResetPassword
        [AllowAnonymous]
        public ActionResult ResetPassword(string code)
        {
            return code == null ? View("Error") : View();
            //return View();
        }

        // POST: /Account/ResetPassword
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Result"] = SuperKingdom.Models.Resources.PaymentViewModelResource.ChgPwdFail;
                return RedirectToAction("ResetPassword", "Account", new { code = model.Code });
            }

            var member = this.MemberManager.GetMember(null, null, model.Email);
            if (member == null)
            {
                // Don't reveal that the user does not exist or is not confirmed
                TempData["Result"] = SuperKingdom.Models.Resources.PaymentViewModelResource.ChgPwdFail;
                return RedirectToAction("ResetPassword", "Account", new { code = model.Code });
            }

            //Find member in MemberIdentity DB by GameCenter DB username
            var user = await UserManager.FindByNameAsync(member.Code);
            if (user == null)
            {
                // Don't reveal that the user does not exist or is not confirmed
                TempData["Result"] = SuperKingdom.Models.Resources.PaymentViewModelResource.ChgPwdFail;
                return RedirectToAction("ResetPassword", "Account", new { code = model.Code });
            }

            var result = await UserManager.ResetPasswordAsync(user.Id, model.Code, model.Password);
            if (result.Succeeded)
            {
                // Store Member Password to Member Table.
                var UpdateMember = this.MemberManager.GetMember(member.Code);
                UpdateMember.Password = model.Password;
                this.MemberManager.UpdateMember(member);
                return RedirectToAction("ResetPasswordConfirmation", "Account");
            }
            else
            {
                TempData["Result"] = SuperKingdom.Models.Resources.PaymentViewModelResource.ChgPwdFail + " : " + result.Errors.ToList()[0];
            }
            //AddErrors(result);
            return RedirectToAction("ResetPassword", "Account", new { code = model.Code });
        }

        //
        // GET: /Account/ResetPasswordConfirmation
        [AllowAnonymous]
        public ActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult ExternalLogin(string provider, string returnUrl)
        {
            // Request a redirect to the external login provider
            return new ChallengeResult(provider, Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl }));
        }

        //
        // GET: /Account/SendCode
        [AllowAnonymous]
        public async Task<ActionResult> SendCode(string returnUrl, bool rememberMe)
        {
            var userId = await SignInManager.GetVerifiedUserIdAsync();
            if (userId == null)
            {
                return View("Error");
            }
            var userFactors = await UserManager.GetValidTwoFactorProvidersAsync(userId);
            var factorOptions = userFactors.Select(purpose => new SelectListItem { Text = purpose, Value = purpose }).ToList();
            return View(new SendCodeViewModel { Providers = factorOptions, ReturnUrl = returnUrl, RememberMe = rememberMe });
        }

        //
        // POST: /Account/SendCode
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> SendCode(SendCodeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }

            // Generate the token and send it
            if (!await SignInManager.SendTwoFactorCodeAsync(model.SelectedProvider))
            {
                return View("Error");
            }
            return RedirectToAction("VerifyCode", new { Provider = model.SelectedProvider, ReturnUrl = model.ReturnUrl, RememberMe = model.RememberMe });
        }

        //
        // GET: /Account/ExternalLoginCallback
        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var loginInfo = await AuthenticationManager.GetExternalLoginInfoAsync();
            if (loginInfo == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in the user with this external login provider if the user already has a login
            var result = await SignInManager.ExternalSignInAsync(loginInfo, isPersistent: false);
            switch (result)
            {
                case SignInStatus.Success:
                    return RedirectToLocal(returnUrl);

                case SignInStatus.LockedOut:
                    return View("Lockout");

                case SignInStatus.RequiresVerification:
                    return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = false });

                case SignInStatus.Failure:
                default:
                    // If the user does not have an account, then prompt the user to create an account
                    ViewBag.ReturnUrl = returnUrl;
                    ViewBag.LoginProvider = loginInfo.Login.LoginProvider;
                    return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { Email = loginInfo.Email });
            }
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Manage");
            }

            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await AuthenticationManager.GetExternalLoginInfoAsync();
                if (info == null)
                {
                    return View("ExternalLoginFailure");
                }
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
                var result = await UserManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await UserManager.AddLoginAsync(user.Id, info.Login);
                    if (result.Succeeded)
                    {
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // POST: /Account/LogOff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut();
            ViewBag.returnUrl = "/";
            TempData["LoginErrorModel"] = Views.Account.Resources.Login_cshtml.errorMessage_SessionLogout;
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public ActionResult Logout()
        {
            AuthenticationManager.SignOut();
            ViewBag.returnUrl = "/";
            TempData["LoginErrorModel"] = Views.Account.Resources.Login_cshtml.errorMessage_SessionLogout;
            return RedirectToAction("Index", "Home");
        }

        //
        // GET: /Account/ExternalLoginFailure
        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        //Post Exists username
        [HttpPost]
        [AllowAnonymous]
        public JsonResult doesUserNameExist(string UserName)
        {
            var user = this.MemberManager.GetMember(UserName);
            return Json(user == null);
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult IsValidDOB(string DOB)
        {
            string[] splitDOB = DOB.Split('-');
            if (splitDOB.Length < 3)
                return Json(false);
            DateTime today = DateTime.Today;
            int age = today.Year - Convert.ToDateTime(DOB).Year;
            if (Convert.ToDateTime(DOB) > today.AddYears(-age))
                age--;
            if (age < 18)
                return Json(false);

            return Json(true);
        }

        #region Helpers

        // Used for XSRF protection when adding external logins
        private const string XsrfKey = "XsrfId";

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            //if (Url.IsLocalUrl(returnUrl))
            //{
            //    return Redirect(returnUrl);
            //}
            return RedirectToAction("Index", "Home");
        }

        internal class ChallengeResult : HttpUnauthorizedResult
        {
            public ChallengeResult(string provider, string redirectUri)
                : this(provider, redirectUri, null)
            {
            }

            public ChallengeResult(string provider, string redirectUri, string userId)
            {
                LoginProvider = provider;
                RedirectUri = redirectUri;
                UserId = userId;
            }

            public string LoginProvider { get; set; }

            public string RedirectUri { get; set; }

            public string UserId { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                var properties = new AuthenticationProperties { RedirectUri = RedirectUri };
                if (UserId != null)
                {
                    properties.Dictionary[XsrfKey] = UserId;
                }
                context.HttpContext.GetOwinContext().Authentication.Challenge(properties, LoginProvider);
            }
        }

        #endregion Helpers
    }
}