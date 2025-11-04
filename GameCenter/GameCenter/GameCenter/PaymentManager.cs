using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.PaymentGateway;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.GameCenter.Extensions;
using IConnectix.GameCenter.PaymentGateway.RouteHandlers;

using Autofac;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.Web.UI;
using System.Web.Routing;
using IConnectix.GameCenter.PaymentGateway.MVC.Controllers;
using IConnectix.GameCenter.Resources;

namespace IConnectix.GameCenter
{

    public interface IPaymentStore
    {
        Payment GetLatestPayment(Member member, bool? fundIn);
    }
    public interface IFundInCallBackURLGenerator
    {
        string FundInRouteNameForFront { get; }
        string FundInRouteNameForBack { get; }
        string GetFundInFrontFullURL(string domain, bool isSecure, object o);
        string GetFundInBackFullURL(string domain, bool isSecure, object o);
        void RegisterFundInRouteForFront(RouteCollection routes, string siteName, bool webForm, bool mvc);
        void RegisterFundInRouteForBack(RouteCollection routes, string siteName, bool webForm, bool mvc);
    }

    public interface IFundInProcessor
    {
        Result<Payment> HandleFundInFrontCallBack(Guid uid, HttpContext context);
        Result HandleFundInBackCallBack(Guid uid, HttpContext context);
        Result SubmitFundInPayment(Member member, string bankCode, decimal amount, HttpContext context, string paymentProviderCode = null);
    }

    public interface IPaymentAccountSelector
    {
        //PaymentAccount GetPaymentAccountFor(Member member, bool forFundIn);

        PaymentAccount GetPaymentAccountFor(Member member, decimal amount, bool forFundIn, string paymentProviderCode = null);

        //PaymentAccount GetCommonPaymentAccountFor(Member member, bool forFundIn);
    }

    public interface IFundOutCallBackURLGenerator
    {
        string FundOutRouteNameForFront { get; }
        string FundOutRouteNameForBack { get; }
        string FundOutRouteNameForCallPost { get; }
        string GetFundOutFrontFullURL(string domain, bool isSecure, object o);
        string GetFundOutBackFullURL(string domain, bool isSecure, object o);
        string GetFundOutCallPostFullURL(string domain, bool isSecure, object o);
        void RegisterFundOutRouteForFront(RouteCollection routes, string siteName, bool webForm, bool mvc);
        void RegisterFundOutRouteForBack(RouteCollection routes, string siteName, bool webForm, bool mvc);
        void RegisterFundOutRouteForCallPost(RouteCollection routes, string siteName, bool webForm, bool mvc);
    }

    public interface IFundOutProcessor
    {
        Result<Payment> HandleFundOutFrontCallBack(Guid uid, HttpContext context);
        Result HandleFundOutBackCallBack(Guid uid, HttpContext context);
        Result<Payment> HandleFundOutCallPost(Guid uid, HttpContext context);

        //Result SubmitFundOutPayment(Member member, MemberBankAccount bankAccount, decimal amount, HttpContext context, string paymentProviderCode = null);
        Result<Payment> HandleFundOutPayment(Member member, MemberBankAccount bankAccount, decimal amount, HttpContext context, string paymentProviderCode = null);

    }


    public interface IOfflineDepositManager
    {
        List<DepositMethod> GetOfflineDepositMethodOptions();

        List<Bank> GetAvailableOfflineBanks(string currencyCode);

        Result SaveOfflineDeposit(Member member, string depositMethod, string bankCode, string bankAccountName, string bankAccountNumber, string bankRefID, decimal amount, DateTime transactionDateTime, string remarks, HttpContext context);
    }



    //public interface  

    public class PaymentManager : IFundInCallBackURLGenerator, IPaymentAccountSelector, IFundInProcessor, IFundOutCallBackURLGenerator, IFundOutProcessor, IOfflineDepositManager, IPaymentStore, IFundOutCheckManager
    {
        public IFundInCallBackURLGenerator FundInCallBackURLGenerator { get; set; }

        public IFundOutCallBackURLGenerator FundOutCallBackURLGenerator { get; set; }

        public IPaymentRepository PaymentRepository { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        public IPaymentAccountSelector PaymentAccountSelector { get; set; }

        public IFundInProcessor FundInProcessor { get; set; }

        public IFundOutProcessor FundOutProcessor { get; set; }

        public IFundOutCheckManager FundOutCheckManager { get; set; }

        public IOfflineDepositRepository OfflineDepositRepository { get; set; }

        public PaymentManager()
        {
        }

        public PaymentManager(IPaymentRepository repository, ISiteCoordinator siteCoordinator)
        {
            this.PaymentRepository = repository;
            this.SiteCoordinator = siteCoordinator;
        }

        /*
        public Result ProceedFundInPayment(int memberID, string bankCode, decimal amount, HttpContext context)
        {
            var member = this.MemberManager.GetMember(memberID: memberID);
            return this.ProceedFundInPayment(member, bankCode, amount, context);
        }*/

        public ICollection<PaymentProvider> GetAvailablePaymentProviders(Member member, bool fundIn)
        {
            var siteName = this.SiteCoordinator.GetSiteName();
            return this.PaymentRepository.GetAvailablePaymentProviders(member.ID, siteName, member.CurrencyCode, fundIn);
        }


        public ICollection<Bank> GetAvailableBanks(Member member, bool fundIn, string paymentProviderCode = null /*params string[] paymentProviderCodes*/)
        {
            return this.PaymentRepository.GetAvailableBanks(this.SiteCoordinator.GetSiteName(), member.CurrencyCode, fundIn, paymentProviderCode);
        }

        public ICollection<Bank> GetBanks(string currency)
        {
            return this.PaymentRepository.GetBanks(currency);
        }


        public ICollection<Payment> GetPayments(Member member, bool? fundIn, DateTime? fromDate, DateTime? toDate)
        {
            return this.PaymentRepository.GetPayments(member, fundIn, fromDate, toDate);
        }

        /*
        public IQueryable<Payment> GetPayments(Member member)
        {
            return this.PaymentRepository.GetPayments(member);
        }
        */

        public Payment GetPayment(long id)
        {
            return this.PaymentRepository.GetPayment(null, id);
        }

        public Result CancelFundOutPayment(long id)
        {
            var payment = this.PaymentRepository.GetPayment(null, id);
            if (payment == null)
                return new Result(Resources.PaymentManagerErrorMessageResource.FundOutCancelFundOutPaymentNull);

            if (payment.PaymentStatusCode != PaymentStatus.Enums.Pending)
            {
                return new Result(Resources.PaymentManagerErrorMessageResource.FundOutCancelFundOutPaymentCannotCanceled);
            }

            payment.PaymentStatus = null;
            payment.PaymentStatusCode = PaymentStatus.Enums.Canceled;
            var save = this.PaymentRepository.UpdatePayment(payment);
            if (!save.Success)
            {
                save.Exception.LogIt("Failed to Save Canceled FundOut");
                return new Result(Resources.PaymentManagerErrorMessageResource.FundOutCancelFundOutPaymentFailedToCanceled);
            }
            return Result.ReturnSuccess();
        }

        #region IFundInProcessor




        public Result SubmitFundInPayment(Member member, string bankCode, decimal amount, HttpContext context, string paymentProviderCode = null)
        {


            // Create and fill up Payment
            var domain = this.SiteCoordinator.GetCurrentSiteDomain();
            var uid = Guid.NewGuid();
            var backURL = this.FundInCallBackURLGenerator.GetFundInBackFullURL(domain, false, new { UID = uid });
            var frontURL = this.FundInCallBackURLGenerator.GetFundInFrontFullURL(domain, false, new { UID = uid });

            //var account = this.PaymentAccountSelector.GetPaymentAccountFor(member, amount, true) ?? this.PaymentAccountSelector.GetCommonPaymentAccountFor(member, true);
            var account = this.PaymentAccountSelector.GetPaymentAccountFor(member, amount, true, paymentProviderCode);

            if (account == null)
            {
                "No Payment Gateway Account assigning.".WarnIt();
                return new Result(Resources.PaymentManagerErrorMessageResource.FundInNoPaymentGatewayAvailable);
            }

            var payment = new Payment()
            {
                PaymentTypeCode = PaymentType.Enums.FundIn,
                PaymentStatusCode = PaymentStatus.Enums.Pending,
                UID = uid,
                MemberBankAccountID = null,
                Amount = amount,
                SiteName = this.SiteCoordinator.GetSiteName(),
                BankCode = bankCode,
                ClientIP = context.GetRequesterIP(),
                Fee = account.PaymentAccountFees.CalculateFee(member.CurrencyCode, amount),
                ReturnURLBack = backURL,
                ReturnURLFront = frontURL,
                PaymentAccountID = account.ID,
                TransactionDate = DateTime.UtcNow.AddMinutes(account.TimezoneOffset ?? 0),
                CurrencyCode = member.CurrencyCode,
                MemberID = member.ID,
            };

            // Add new Payment record to DB
            var createAction = this.PaymentRepository.CreatePayment(payment);
            if (!createAction.Success)
            {
                //createAction.LogMeIfExceptionNotNull("Create Payment Error ");
                //createAction.WarnMeIfValidationNotEmpty("Create Payment failed to Validate");
                return new Result(Resources.PaymentManagerErrorMessageResource.FundInFailedToCreate);
            }


            var result = new Func<SubmissionResult>(() =>
            {
                var gatewayAccount = account.GetPaymentGatewayAccount();
                var submitter = gatewayAccount.GetFundInSubmitter();
                var submission = payment.ToFundInSubmission(context);
                var submissionResult = submitter.ProcessSubmit(submission, context);
                return submissionResult;

            }).CallWithTryCatchEnvelope();

            if (!result.Success || result.Return != SubmissionResult.Success)
            {
                if (result.Exception != null)
                    result.Exception.LogIt("ProceedFundInPayment hitting error ", refTableName: RefTable.Enums.Payment, refID: payment.ID);

                payment.PaymentStatusCode = PaymentStatus.Enums.Canceled;
                var updateResult = this.PaymentRepository.UpdatePayment(payment);
                if (!updateResult.Success)
                {
                    //updateResult.LogMeIfExceptionNotNull("Failed to update Payment Status to Canceled");
                    //updateResult.WarnMeIfValidationNotEmpty("Update Payment Status failed to validate");
                }

                return new Result(Resources.PaymentManagerErrorMessageResource.FundInFailedToProceed);

            }
            //context.Response.End();
            return new Result(true);
        }

        public Result<Payment> HandleFundInFrontCallBack(Guid uid, HttpContext context)
        {
            var valid = this.PaymentRepository.IsValidSubmissionUID(uid);
            if (!valid) return new Result<Payment>(false);

            var payment = this.PaymentRepository.GetPayment(uid);

            var processResult = new Func<ResponseResult>(() =>
            {
                var gatewayAccount = payment.PaymentAccount.GetPaymentGatewayAccount();
                var submission = payment.ToFundInSubmission(context);
                var responder = gatewayAccount.GetFundInResponder();
                var response = responder.HandleFrontResponse(submission, context);
                return response;

            }).CallWithTryCatchEnvelope(3, 1000);

            if (!processResult.Success)
            {
                if (processResult.Exception != null)
                    processResult.Exception.LogIt("Failed to handle FundIn Front Callback", refTableName: RefTable.Enums.Payment, refID: payment.ID);

                return new Result<Payment>(payment, Resources.PaymentManagerErrorMessageResource.FundInFailedtoHandleFrontCallBack);
            }

            //if(processResult.Return == ResponseResult.Processing)

            payment = this.PaymentRepository.GetPayment(uid);
            return new Result<Payment>(processResult.Success, payment);
        }

        public Result HandleFundInBackCallBack(Guid uid, HttpContext context)
        {
            var valid = this.PaymentRepository.IsValidSubmissionUID(uid);
            if (!valid) return new Result(false);

            var payment = this.PaymentRepository.GetPayment(uid);

            var processResult = new Func<ResponseResult>(() =>
            {
                var gatewayAccount = payment.PaymentAccount.GetPaymentGatewayAccount();
                var submission = payment.ToFundInSubmission(context);
                var responder = gatewayAccount.GetFundInResponder();
                var response = responder.HandleBackResponse(submission, context);
                return response;

            }).CallWithTryCatchEnvelope(3, 1000);

            if (!processResult.Success)
            {
                processResult.Exception.LogIt("Failed to handle FundIn Back Callback", refTableName: RefTable.Enums.Payment, refID: payment.ID);
                //return new Result(processResult.Success, processResult.Exception);
            }


            // Update DB
            var responseResult = processResult.Return;

            payment.PaymentStatus = null;
            payment.PaymentStatusCode = PaymentStatusCodeReference.ContainsKey(responseResult.Code) ? PaymentStatusCodeReference[responseResult.Code] : PaymentStatus.Enums.Failed;
            var updateResult = this.PaymentRepository.UpdatePayment(payment);

            if (!updateResult.Success && updateResult.Exception != null)
            {
                updateResult.Exception.LogIt("Payment Manager failed to update payment.", refTableName: RefTable.Enums.Payment, refID: payment.ID);
                //updateResult.WarnMeIfValidationNotEmpty("Failed to update FundIn BackReponse coz of invalidate.", refTableName: RefTable.Enums.Payment, refID: payment.ID);
                //updateResult.LogMeIfExceptionNotNull("Failed to update FundIn BackReponse coz of exception", refTableName: RefTable.Enums.Payment, refID: payment.ID);
            }
            return updateResult;
        }

        private Dictionary<string, string> PaymentStatusCodeReference = new Dictionary<string, string>()
        {
            {"Success", PaymentStatus.Enums.Done},
            {"Processing", PaymentStatus.Enums.Processing}, 
            {"Approved", PaymentStatus.Enums.Done}, 
            {"Canceled", PaymentStatus.Enums.Failed}, 
            {"Done", PaymentStatus.Enums.Done}, 
            {"Failed", PaymentStatus.Enums.Failed}, 
            {"Pending", PaymentStatus.Enums.Pending}, 
            {"Rejected", PaymentStatus.Enums.Failed}, 
        };

        #endregion

        #region IPaymentAccountSelector

        public PaymentAccount GetPaymentAccountFor(Member m, bool forFundIn)
        {
            if (m.PaymentAccounts != null)
            {
                var assignedMemberPaymentAcccount = m.PaymentAccounts.Where(x => (x.Active ?? false) && (x.SupportFundIn == forFundIn) || (x.SupportFundOut == (!forFundIn))).FirstOrDefault();
                if (assignedMemberPaymentAcccount != null) return assignedMemberPaymentAcccount;
            }
            return null;
        }

        public PaymentAccount GetPaymentAccountFor(Member member, decimal amount, bool forFundIn, string paymentProviderCode = null)
        {
            if (forFundIn)
                return this.PaymentRepository.GetMemberFundInPaymentAccount(member.ID, member.SiteName, member.CurrencyCode, amount, paymentProviderCode);
            else
                return this.PaymentRepository.GetMemberFundOutPaymentAccount(member.ID, member.SiteName, member.CurrencyCode, amount, paymentProviderCode);
        }

        //public PaymentAccount GetCommonPaymentAccountFor(Member m, bool fundIn)
        //{
        //    return this.PaymentRepository.GetSiteNextPaymentAccount(this.SiteCoordinator.GetSiteName(), fundIn);
        //}

        #endregion

        #region IFundInCallBackURLGenerator

        public string GetFundInFrontFullURL(string domain, bool isSecure, object o)
        {
            var r = RouteTable.Routes.GetVirtualPath(HttpContext.Current.Request.RequestContext, this.FundInRouteNameForFront, new RouteValueDictionary(o));
            if (r == null) return string.Empty;
            return string.Format("http{0}://{1}{2}", isSecure ? "s" : "", domain, r.VirtualPath);
        }

        public string GetFundInBackFullURL(string domain, bool isSecure, object o)
        {
            var r = RouteTable.Routes.GetVirtualPath(HttpContext.Current.Request.RequestContext, this.FundInRouteNameForBack, new RouteValueDictionary(o));
            if (r == null) return string.Empty;
            return string.Format("http{0}://{1}{2}", isSecure ? "s" : "", domain, r.VirtualPath);
        }

        public string FundInRouteNameForFront
        {
            get { return "FundInFrontURL"; }
        }

        public string FundInRouteNameForBack
        {
            get { return "FundInBackURL"; }
        }

        public void RegisterFundInRouteForFront(RouteCollection routes, string siteName, bool webForm, bool mvc)
        {
            var c = this.SiteCoordinator;
            var site = c.GetSpecificSite(siteName);


            if (webForm)
                FundInFrontResponseRouteHandler.RegisterRoute(routes, site.FundInFrontURLFormat);

            if (mvc)
                FundInController.ConfigureFrontCallBackRoute(routes, site.FundInFrontURLFormat);
        }

        public void RegisterFundInRouteForBack(RouteCollection routes, string siteName, bool webForm, bool mvc)
        {
            var c = this.SiteCoordinator;
            var site = c.GetSpecificSite(siteName);

            if (webForm)
                FundInBackResponseRouteHandler.RegisterRoute(routes, site.FundInBackURLFormat);

            if (mvc)
                FundInController.ConfigureBackCallBackRoute(routes, site.FundInBackURLFormat);
        }

        #endregion



        #region IFundOutCallBackURLGenerator

        public string FundOutRouteNameForFront
        {
            get { return "FundOutFrontURL"; }
        }

        public string FundOutRouteNameForBack
        {
            get { return "FundOutBackURL"; }
        }

        public string FundOutRouteNameForCallPost
        {
            get { return "FundOutCallPost"; }
        }

        public string GetFundOutFrontFullURL(string domain, bool isSecure, object o)
        {
            var r = RouteTable.Routes.GetVirtualPath(HttpContext.Current.Request.RequestContext, this.FundOutRouteNameForFront, new RouteValueDictionary(o));
            if (r == null) return string.Empty;
            return string.Format("http{0}://{1}{2}", isSecure ? "s" : "", domain, r.VirtualPath);
        }

        public string GetFundOutBackFullURL(string domain, bool isSecure, object o)
        {
            var r = RouteTable.Routes.GetVirtualPath(HttpContext.Current.Request.RequestContext, this.FundOutRouteNameForBack, new RouteValueDictionary(o));
            if (r == null) return string.Empty;
            return string.Format("http{0}://{1}{2}", isSecure ? "s" : "", domain, r.VirtualPath);
        }

        public string GetFundOutCallPostFullURL(string domain, bool isSecure, object o)
        {
            var r = RouteTable.Routes.GetVirtualPath(HttpContext.Current.Request.RequestContext, this.FundOutRouteNameForCallPost, new RouteValueDictionary(o));
            if (r == null) return string.Empty;
            return string.Format("http{0}://{1}{2}", isSecure ? "s" : "", domain, r.VirtualPath);
        }

        public void RegisterFundOutRouteForFront(RouteCollection routes, string siteName, bool webForm, bool mvc)
        {
            var c = this.SiteCoordinator;
            var site = c.GetSpecificSite(siteName);


            if (webForm)
                FundOutFrontResponseRouteHandler.RegisterRoute(routes, site.FundOutFrontURLFormat);

            if (mvc)
                FundOutController.ConfigureFrontCallBackRoute(routes, site.FundOutFrontURLFormat);
        }

        public void RegisterFundOutRouteForBack(RouteCollection routes, string siteName, bool webForm, bool mvc)
        {
            var c = this.SiteCoordinator;
            var site = c.GetSpecificSite(siteName);

            if (webForm)
                FundOutBackResponseRouteHandler.RegisterRoute(routes, site.FundOutBackURLFormat);

            if (mvc)
                FundOutController.ConfigureBackCallBackRoute(routes, site.FundOutBackURLFormat);
        }

        public void RegisterFundOutRouteForCallPost(RouteCollection routes, string siteName, bool webForm, bool mvc)
        {
            var c = this.SiteCoordinator;
            var site = c.GetSpecificSite(siteName);

            if (webForm)
            {
                // not yet 
            }


            if (mvc)
                FundOutController.ConfigureCallPostRoute(routes, "FundOut/CallPost/{UID}");
        }

        #endregion

        #region IFundOutProcessor

        public Result<Payment> HandleFundOutFrontCallBack(Guid uid, HttpContext context)
        {
            var valid = this.PaymentRepository.IsValidSubmissionUID(uid);
            if (!valid) return new Result<Payment>(false);

            var payment = this.PaymentRepository.GetPayment(uid);
            var language = context.GetUILanguage();

            var processResult = new Func<ResponseResult>(() =>
            {
                var gatewayAccount = payment.PaymentAccount.GetPaymentGatewayAccount();
                var submission = payment.ToFundOutSubmission(language);
                var responder = gatewayAccount.GetFundOutResponder();
                var response = responder.HandleFrontResponse(submission, context);
                return response;

            }).CallWithTryCatchEnvelope(3, 1000);

            if (!processResult.Success)
            {
                processResult.Exception.LogIt("Failed to handle FundOut Front Callback", refTableName: RefTable.Enums.Payment, refID: payment.ID);

                return new Result<Payment>(payment, Resources.PaymentManagerErrorMessageResource.FundOutFailedtoHandleFrontCallBack);
            }

            payment = this.PaymentRepository.GetPayment(uid);
            return new Result<Payment>(processResult.Success, payment);
        }

        public Result HandleFundOutBackCallBack(Guid uid, HttpContext context)
        {
            var valid = this.PaymentRepository.IsValidSubmissionUID(uid);
            if (!valid) return new Result(false);

            var payment = this.PaymentRepository.GetPayment(uid);
            var language = context.GetUILanguage();

            var processResult = new Func<ResponseResult>(() =>
            {
                var gatewayAccount = payment.PaymentAccount.GetPaymentGatewayAccount();
                var submission = payment.ToFundOutSubmission(language);
                var responder = gatewayAccount.GetFundOutResponder();
                var response = responder.HandleFrontResponse(submission, context);
                return response;

            }).CallWithTryCatchEnvelope(3, 1000);

            if (!processResult.Success)
            {
                processResult.Exception.LogIt("Failed to handle FundOut Back Callback", refTableName: RefTable.Enums.Payment, refID: payment.ID);
                //return new Result(processResult.Success, processResult.Exception);
            }

            // Update DB
            var responseResult = processResult.Return;
            payment.PaymentStatus = null;
            payment.PaymentStatusCode = (responseResult == ResponseResult.Success) ? PaymentStatus.Enums.Done : PaymentStatus.Enums.Failed;
            var updateResult = this.PaymentRepository.UpdatePayment(payment);

            if (!updateResult.Success)
            {
                //updateResult.WarnMeIfValidationNotEmpty("Failed to update FundIn BackReponse coz of invalidate.", refTableName: RefTable.Enums.Payment, refID: payment.ID);
                //updateResult.LogMeIfExceptionNotNull("Failed to update FundIn BackReponse coz of exception", refTableName: RefTable.Enums.Payment, refID: payment.ID);
            }
            return updateResult;
        }

        public Result<Payment> HandleFundOutCallPost(Guid uid, HttpContext context)
        {
            var valid = this.PaymentRepository.IsValidSubmissionUID(uid);
            if (!valid) return new Result<Payment>(false, @return: null);

            var payment = this.PaymentRepository.GetPayment(uid);
            var language = context.GetUILanguage();

            var account = payment.PaymentAccount;

            if (account == null)
            {
                "Warning! Missing Fundout PaymentAccount".WarnIt();
                return new Result<Payment>(payment, Resources.PaymentManagerErrorMessageResource.FundOutNoPaymentGatewayAvailable);
            }

            if (payment.PaymentStatusCode != FundOutStatusReference.Verified || payment.PaymentStatusCode != FundOutStatusReference.Checked)
                return new Result<Payment>(payment, Resources.PaymentManagerErrorMessageResource.FundOutNotPost);

            var result = new Func<SubmissionResult>(() =>
            {
                var gatewayAccount = account.GetPaymentGatewayAccount();
                var submitter = gatewayAccount.GetFundOutSubmitter();
                var submission = payment.ToFundOutSubmission(language);
                var submissionResult = submitter.PostSubmit(submission);
                return submissionResult;

            }).CallWithTryCatchEnvelope();

            if (!result.Success && result.Exception != null)
            {
                result.Exception.LogIt("PaymentProvide Failed to post FundOutPayment", refTableName: RefTable.Enums.Payment, refID: payment.ID);
            }

            payment.PaymentStatusCode = (!result.Success || result.Return != SubmissionResult.Success) ? FundOutStatusReference.Canceled : FundOutStatusReference.Processing;
            var updateResult = this.PaymentRepository.UpdatePayment(payment);
            if (!updateResult.Success)
            {
                updateResult.Exception.LogIt("Failed to save FundOutPayment Status.", refTableName: RefTable.Enums.Payment, refID: payment.ID);
                return new Result<Payment>(payment, Resources.PaymentManagerErrorMessageResource.FundOutFailedToProceed);
            }

            return Result<Payment>.ReturnSuccess(payment);
            //return new Result<Payment>(true);


        }

        internal class FundOutStatusReference
        {
            //public const string Created = "Created";
            public const string Pending = "Pending";
            public const string Canceled = "Canceled";
            public const string Verified = "Verified"; // did by human manualy 
            public const string Checked = "Checked"; // did by machine 

            //public const string Waitting = "Waitting";
            public const string Processing = "Processing";

            public const string Done = "Done";
            public const string Failed = "Failed";
            public const string Approved = "Approved";
            public const string Rejected = "Rejected";

        }

        public MemberManager MemberManager { get; set; }

        #region IFundOutCheckManager
        public IEnumerable<IFundOutChecker> FundOutCheckers { get; set; }

        /*
        public IEnumerable<PaymentFundOutCheckResult> CheckFundOut(Member member, Payment payment, PaymentAccount account, HttpContext context)
        {
            if (this.FundOutCheckers == null || this.FundOutCheckers.Count() == 0) return null;

            var language = context.GetUILanguage();

            var submission = payment.ToFundOutSubmission(language);
            var checkedResults = this.FundOutCheckers.Select(x =>
            {
                var result = new Func<Tuple<string, CheckedResult, bool>>(() =>
                {
                    return new Tuple<string, CheckedResult, bool>(x.Subject, x.CheckValidation(member, account, submission), x.CheckOneTimeOnly);

                }).CallWithTryCatchEnvelope();

                if (!result.Success)
                    result.Exception.LogIt("FundOut Checker hit error", null, "FundOutPayment", payment.ID);

                return result.Return;
            }).Where(x => x != null).ToList();

            var paymentFundOutCheckResult = checkedResults.ConvertAll(x =>
            {
                return new PaymentFundOutCheckResult()
                {
                    PaymentID = payment.ID,
                    Subject = x.Item1,
                    ResultCode = (x.Item2 == CheckedResult.Valid ? "Passed" : "Failed"),
                    Details = string.Format("{1}", x.Item2.Result, x.Item2.Message),
                    CheckOneTimeOnly = x.Item3
                };
            });

            this.PaymentRepository.CreatePaymentCheckings(paymentFundOutCheckResult);

            return paymentFundOutCheckResult;
        }*/

        public IEnumerable<PaymentFundOutCheckResult> CheckFundOut(long paymentID, bool checkAll = true)
        {
            var payment = this.PaymentRepository.GetPayment(null, paymentID);
            if (payment == null || payment.PaymentTypeCode != PaymentType.Enums.FundOut) return null;

            var member = this.MemberManager.GetMember(null, payment.MemberID);
            var account = payment.PaymentAccount;
            var submission = payment.ToFundOutSubmission("en-us");


            this.PaymentRepository.DeletePaymentCheckings(paymentID, !checkAll);

            var checkedResults = this.FundOutCheckers.Where(x => (checkAll || x.CheckOneTimeOnly != true)).Select(x =>
            {

                var result = new Func<Tuple<string, CheckedResult, bool>>(() =>
                {
                    return new Tuple<string, CheckedResult, bool>(x.Subject, x.CheckValidation(member, account, submission), x.CheckOneTimeOnly);

                }).CallWithTryCatchEnvelope();

                if (!result.Success)
                    result.Exception.LogIt("FundOut Checker hit error during chack again.", null, "FundOutPayment", payment.ID);

                return result.Return;
            }).Where(x => x != null).ToList();

            var paymentFundOutCheckResult = checkedResults.ConvertAll(x =>
            {
                return new PaymentFundOutCheckResult()
                {
                    PaymentID = payment.ID,
                    Subject = x.Item1,
                    ResultCode = (x.Item2 == CheckedResult.Valid ? "Passed" : "Failed"),
                    Details = string.Format("{1}", x.Item2.Result, x.Item2.Message),
                    CheckOneTimeOnly = x.Item3
                };
            });

            this.PaymentRepository.CreatePaymentCheckings(paymentFundOutCheckResult);
            return paymentFundOutCheckResult;
        }

        #endregion

        public Result<Payment> HandleFundOutPayment(Member member, MemberBankAccount bankAccount, decimal amount, HttpContext context, string paymentProviderCode = null)
        {
            if (amount > member.MemberBalances.Where(x => x.VendorAccountName == "MAIN").FirstOrDefault().Amount)
                return new Result<Payment>(null, Resources.PaymentManagerErrorMessageResource.FundOutAmountNotEnough);


            // Create and fill up Payment
            var domain = this.SiteCoordinator.GetCurrentSiteDomain();
            var secure = this.SiteCoordinator.Site.UsingSSL ?? false;
            var offset = this.SiteCoordinator.Site.TimezoneOffset ?? 0;
            var uid = Guid.NewGuid();
            var backURL = this.FundOutCallBackURLGenerator.GetFundOutBackFullURL(domain, secure, new { UID = uid });
            var frontURL = this.FundOutCallBackURLGenerator.GetFundOutFrontFullURL(domain, secure, new { UID = uid });
            var postURL = this.FundOutCallBackURLGenerator.GetFundOutCallPostFullURL(domain, secure, new { UID = uid });


            var account = this.PaymentAccountSelector.GetPaymentAccountFor(member, amount, false, paymentProviderCode);

            //if (account == null)
            //{
            //"No Payment Gateway Account assigning.".WarnIt();
            //return new Result(Resources.PaymentManagerErrorMessageResource.FundOutNoPaymentGatewayAvailable);
            //}

            var payment = new Payment()
            {
                PaymentTypeCode = PaymentType.Enums.FundOut,
                PaymentStatusCode = FundOutStatusReference.Pending,
                UID = uid,
                MemberBankAccount = bankAccount,
                MemberBankAccountID = bankAccount.ID,
                Amount = amount,
                SiteName = this.SiteCoordinator.GetSiteName(),
                BankCode = bankAccount.BankCode,
                ClientIP = context.GetRequesterIP(),
                ReturnURLBack = backURL,
                ReturnURLFront = frontURL,
                CallSubmitURL = postURL,
                //PaymentAccountID = account.ID,
                //Fee = account.PaymentAccountFees.CalculateFee(member.CurrencyCode, amount),
                TransactionDate = DateTime.UtcNow.AddMinutes(offset),
                CurrencyCode = member.CurrencyCode,
                MemberID = member.ID,
            };
            if (account != null)
            {
                payment.PaymentAccountID = account.ID;
                payment.Fee = account.PaymentAccountFees.CalculateFee(member.CurrencyCode, amount);
                payment.TransactionDate = DateTime.UtcNow.AddMinutes(account.TimezoneOffset ?? offset);
            }

            // Add new Payment record to DB
            var createAction = this.PaymentRepository.CreatePayment(payment);
            if (!createAction.Success)
            {
                createAction.Exception.LogIt("Failed to create FundOutPayment.");
                return new Result<Payment>(payment, Resources.PaymentManagerErrorMessageResource.FundOutFailedToCreate);
            }

            //var checkedResults = this.FundOutCheckManager.CheckFundOut(member, payment, account, context);

            var checkedResults = this.FundOutCheckManager.CheckFundOut(payment.ID, true);

            bool allvalid = checkedResults.All(x => x.ResultCode == "Passed");
            if (!allvalid || account == null)
            {
                return new Result<Payment>(true, @return: payment);
            }
            else
            {
                payment.PaymentStatusCode = FundOutStatusReference.Checked;
                this.PaymentRepository.UpdatePayment(payment);
                return HandleFundOutCallPost(uid, context);
            }

            //if (this.FundOutCheckers != null && this.FundOutCheckers.Count() > 0)
            //{
            //    var submission = payment.ToFundOutSubmission(context);
            //    var checkedResults = this.FundOutCheckers.Select(x =>
            //    {
            //        var result = new Func<Tuple<string, CheckedResult>>(() =>
            //        {
            //            return new Tuple<string, CheckedResult>(x.Subject, x.CheckValidation(member, account, submission));
            //        }).CallWithTryCatchEnvelope();
            //        if (!result.Success)
            //            result.Exception.LogIt("FundOut Checker hit error", null, "FundOutPayment", payment.ID);
            //        return result.Return;
            //    }).Where(x => x != null).ToList();

            //    var checkings = checkedResults.ConvertAll(x =>
            //    {
            //        return new PaymentFundOutCheckResult()
            //        {
            //            PaymentID = payment.ID,
            //            Subject = x.Item1,
            //            ResultCode = (x.Item2 == CheckedResult.Valid ? "Passed" : "Failed"),
            //            Details = string.Format("{1}", x.Item2.Result, x.Item2.Message)
            //        };
            //    });
            //    var createCheckingsResult = this.PaymentRepository.CreatePaymentCheckings(checkings);

            //    bool allvalid = checkedResults.All(x => x.Item2 == CheckedResult.Valid);
            //    if (!allvalid)
            //    {
            //        return new Result<Payment>(true, @return: payment);
            //    }
            //    else
            //    {
            //        payment.PaymentStatusCode = FundOutStatusReference.Checked;
            //        this.PaymentRepository.UpdatePayment(payment);
            //    }
            //};






        }

        #endregion






        #region IOfflineDepositProcessor

        public Result SaveOfflineDeposit(Member member, string transferMethod, string bankCode, string bankAccountName, string bankAccountNumber, string bankRefID, decimal amount, DateTime transactionDateTime, string remarks, HttpContext context)
        {
            var domain = this.SiteCoordinator.GetCurrentSiteDomain();
            var uid = Guid.NewGuid();
            var backURL = "";
            var frontURL = "";

            var account = this.PaymentAccountSelector.GetPaymentAccountFor(member, amount, true, "Offline");

            if (account == null)
            {
                "No Payment Gateway Account assigning.".WarnIt();
                return new Result(Resources.PaymentManagerErrorMessageResource.FundInNoPaymentGatewayAvailable);
            }

            var siteName = this.SiteCoordinator.GetSiteName();

            var payment = new Payment()
            {
                PaymentTypeCode = PaymentType.Enums.FundIn,
                PaymentStatusCode = PaymentStatus.Enums.Pending,
                UID = uid,
                MemberBankAccountID = null,
                Amount = amount,
                SiteName = siteName,
                BankCode = bankCode,
                ClientIP = context.GetRequesterIP(),
                Fee = account.PaymentAccountFees.CalculateFee(member.CurrencyCode, amount),
                ReturnURLBack = backURL,
                ReturnURLFront = frontURL,
                PaymentAccountID = account.ID,
                TransactionDate = DateTime.UtcNow.AddMinutes(account.TimezoneOffset ?? 0),
                CurrencyCode = member.CurrencyCode,
                MemberID = member.ID,
            };

            var createAction = this.PaymentRepository.CreatePayment(payment);
            if (!createAction.Success)
            {
                return new Result(Resources.PaymentManagerErrorMessageResource.FundInFailedToCreate);
            }

            //  Create Deposit here.

            var deposit = new Deposit()
            {
                Amount = amount,
                BankAccountName = bankAccountName,
                BankAccountNumber = bankAccountNumber,
                BankCode = bankCode,
                CurrencyCode = member.CurrencyCode,
                CustomerRemarks = remarks,
                DepositMethodCode = transferMethod,
                MemberID = member.ID,
                PaymentID = payment.ID,
                DepositStatusCode = DepositStatus.Enums.Pending,
                TransactionDate = transactionDateTime,
                BankRefID = bankRefID,
                SiteName = siteName,
                DepositAccountName = account.Name
            };

            var oresult = this.OfflineDepositRepository.SaveDeposit(deposit);

            if (!oresult.Success && oresult.Exception != null)
            {
                oresult.Exception.LogIt("Offline Deposit failed to save");
                return new Result(Resources.PaymentManagerErrorMessageResource.FundInFailedToProceed);
            }


            return new Result(true);


            //var result = new Func<SubmissionResult>(() =>
            //{
            //    var gatewayAccount = account.GetPaymentGatewayAccount();
            //    var submitter = gatewayAccount.GetOfflineFundInSubmitter();
            //    var submission = new OfflineFundInSubmission()
            //    {
            //        Amount = amount,
            //        BankAccountName = bankAccountName,
            //        BankAccountNumber = bankAccountNumber,
            //        BankCode = bankCode,
            //        Currency = payment.CurrencyCode,
            //        RefID = refID,
            //        TransactionTime = transactionDateTime,
            //        TransferMethod = transferMethod,
            //        CustomerID = member.ID.ToString(),
            //        ID = payment.ID,
            //        Remarks = remarks
            //    };
            //    var submissionResult = submitter.SaveSubmit(submission, context);
            //    return submissionResult;
            //}).CallWithTryCatchEnvelope();


            //if (!result.Success || result.Return != SubmissionResult.Success)
            //{
            //    if (result.Exception != null)
            //        result.Exception.LogIt("ProceedFundInPayment hitting error ", refTableName: RefTable.Enums.Payment, refID: payment.ID);

            //    payment.PaymentStatusCode = PaymentStatus.Enums.Canceled;
            //    var updateResult = this.PaymentRepository.UpdatePayment(payment);
            //    if (!updateResult.Success && updateResult.Exception!=null)
            //    {
            //        updateResult.Exception.LogIt("Update payment failed to update PaymentStatusCode = pending.");
            //    }

            //    return new Result(Resources.PaymentManagerErrorMessageResource.FundInFailedToProceed);

            //}

            //return new Result(true);
        }

        public Result SaveOfflineDeposit(Member member, string transferMethod, int receiverAccountId, decimal amount, string senderBankAccountName, string verificationCode, DateTime? transactionDateTime, string senderDepositBranch, HttpContext context)
        {
            try
            {
                bool isExistCode = OfflineDepositRepository.IsVerificationCodeExist(member.ID, receiverAccountId, amount,
                    verificationCode);

                if(isExistCode)
                    return new Result(PaymentManagerErrorMessageResource.FundInDuplicateVerificationCode);

                var domain = this.SiteCoordinator.GetCurrentSiteDomain();
                var uid = Guid.NewGuid();
                var backURL = "";
                var frontURL = "";

                var account = this.PaymentAccountSelector.GetPaymentAccountFor(member, amount, true, "Offline");

                if (account == null)
                {
                    "No Payment Gateway Account assigning.".WarnIt();
                    return new Result(PaymentManagerErrorMessageResource.FundInNoPaymentGatewayAvailable);
                }

                var siteName = this.SiteCoordinator.GetSiteName();
                var dateNow = DateTime.UtcNow;
                var payment = new Payment()
                {
                    PaymentTypeCode = PaymentType.Enums.FundIn,
                    PaymentStatusCode = PaymentStatus.Enums.Pending,
                    UID = uid,
                    Amount = amount,
                    SiteName = siteName,
                    ClientIP = context.GetRequesterIP(),
                    Fee = account.PaymentAccountFees.CalculateFee(member.CurrencyCode, amount),
                    ReturnURLBack = backURL,
                    ReturnURLFront = frontURL,
                    PaymentAccountID = account.ID,
                    TransactionDate = dateNow,
                    CurrencyCode = member.CurrencyCode,
                    MemberID = member.ID,
                };

                var createAction = this.PaymentRepository.CreatePayment(payment);
                if (!createAction.Success)
                {
                    return new Result(PaymentManagerErrorMessageResource.FundInFailedToCreate);
                }

                //  Create Deposit here.
                //receiverAccountId
                var deposit = new Deposit()
                {
                    Amount = amount,
                    BankAccountName = senderBankAccountName,
                    CurrencyCode = member.CurrencyCode,
                    DepositMethodCode = transferMethod,
                    MemberID = member.ID,
                    PaymentID = payment.ID,
                    DepositStatusCode = DepositStatus.Enums.Pending,
                    TransactionDate = dateNow,
                    SiteName = siteName,
                    DepositAccountName = account.Name,
                    VerificationCode = verificationCode,
                    Branch = senderDepositBranch,
                    DepositBankAccountID = receiverAccountId,
                    CreatedBy = member.Code,
                    CreatedDate = dateNow,
                    DepositDate = transactionDateTime,
                };

                var oresult = this.OfflineDepositRepository.SaveDeposit(deposit);

                if (!oresult.Success && oresult.Exception != null)
                {
                    oresult.Exception.LogIt("Offline Deposit failed to save");
                    return new Result(PaymentManagerErrorMessageResource.FundInFailedToProceed);
                }


                return new Result(true);
            }
            catch (Exception ex)
            {
                ex.LogIt();
                return new Result(false);
            }
        }

        public List<DepositMethod> GetOfflineDepositMethodOptions()
        {
            return OfflineDepositRepository.GetDepositMethods();
        }

        public List<DepositBankAccount> GetOfflineDepositBankAccounts(int memberId, string siteName)
        {
            return OfflineDepositRepository.GetDepositBankAccounts(memberId, siteName);
        }

        public List<Bank> GetAvailableOfflineBanks(string currencyCode)
        {
            return OfflineDepositRepository.GetBanks(currencyCode);
        }

        public string GetVerificationCode(Member member, int paymentBankAccountId, decimal amount)
        {
            return OfflineDepositRepository.GetVerificationCode(member, paymentBankAccountId, amount);
        }

        #endregion


        #region IPaymentStore

        public Payment GetLatestPayment(Member member, bool? fundIn)
        {
            return this.PaymentRepository.GetLatestPayment(member, fundIn, PaymentStatus.Enums.Approved, PaymentStatus.Enums.Done);
        }


        #endregion








    }

    public static class PaymentExtensions
    {
        public static decimal CalculateFee(this ICollection<PaymentAccountFee> fees, string currencyCode, decimal amount)
        {
            var fee = (from a in fees
                       where a.Active == true
                       && a.CurrencyCode == currencyCode
                       && (
                          (a.FeeType == Fee.Enums.Fixed && (a.AmountMin == null || a.AmountMin <= amount) && (a.AmountMax == null || a.AmountMax > amount))
                       || (a.FeeType == Fee.Enums.Rate && (a.AmountMin == null || a.AmountMin <= amount) && (a.AmountMax == null || a.AmountMax > amount))
                       )
                       select a).FirstOrDefault();
            return (fee == null) ? 0 : (fee.FeeType == Fee.Enums.Fixed) ? fee.FeeAmount.Value : (fee.FeeRate.Value * amount).RoundUp(2);
        }

        public static OfflineFundInSubmission ToOfflineFundInSubmission(this Payment p, HttpContext context)
        {
            return new OfflineFundInSubmission()
            {

            };
        }

        public static FundInSubmission ToFundInSubmission(this Payment p, HttpContext context)
        {
            return new FundInSubmission()
            {
                Amount = p.Amount.Value,
                BankCode = p.BankCode,
                ClientIP = context.GetRequesterIP(),
                Currency = p.CurrencyCode,
                CustomerID = p.MemberID.ToString(),
                ID = p.ID,
                Language = context.GetUILanguage(),
                ReturnURLBack = p.ReturnURLBack,
                ReturnURLFront = p.ReturnURLFront,
                TransactionTime = p.TransactionDate.Value,
                UID = p.UID.Value
            };
        }

        //public static FundOutSubmission ToFundOutSubmission(this Payment p, HttpContext context)
        //{
        //    return new FundOutSubmission()
        //    {
        //        Amount = p.Amount.Value,
        //        BankCode = p.BankCode,
        //        ClientIP = p.ClientIP,
        //        Currency = p.CurrencyCode,
        //        CustomerID = p.MemberID.ToString(),
        //        ID = p.ID,
        //        Language = context.GetUILanguage(),
        //        ReturnURLBack = p.ReturnURLBack,
        //        ReturnURLFront = p.ReturnURLFront,
        //        TransactionTime = p.TransactionDate.Value,
        //        UID = p.UID.Value,
        //        BankAccountName = p.MemberBankAccount.AccountName,
        //        BankAccountNumber = p.MemberBankAccount.AccountNumber,
        //        CreatedDate = p.CreatedDate.Value,
        //        CreatedBy = p.CreatedBy
        //    };
        //}

        public static FundOutSubmission ToFundOutSubmission(this Payment p, string language)
        {
            return new FundOutSubmission()
            {
                Amount = p.Amount.Value,
                BankCode = p.BankCode,
                ClientIP = p.ClientIP,
                Currency = p.CurrencyCode,
                CustomerID = p.MemberID.ToString(),
                ID = p.ID,
                Language = language,
                ReturnURLBack = p.ReturnURLBack,
                ReturnURLFront = p.ReturnURLFront,
                TransactionTime = p.TransactionDate.Value,
                UID = p.UID.Value,
                BankAccountName = p.MemberBankAccount.AccountName,
                BankAccountNumber = p.MemberBankAccount.AccountNumber,
                CreatedDate = p.CreatedDate.Value,
                CreatedBy = p.CreatedBy
            };
        }

        public static IPaymentAccountIntegratorProvider MapAccordingPaymentGatewayAccountProvider(this PaymentProvider p)
        {
            return DependencyFactory.Resolve<IPaymentAccountIntegratorProvider>(p.Code);
        }

        public static IPaymentAccountIntegrator GetPaymentGatewayAccount(this PaymentAccount a)
        {
            var p = a.PaymentProvider.MapAccordingPaymentGatewayAccountProvider();
            var aa = p.GetAccount(a.Name);
            return aa;
        }

    }


}
