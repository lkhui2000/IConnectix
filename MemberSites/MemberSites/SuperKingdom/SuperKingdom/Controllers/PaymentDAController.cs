using IConnectix.Bonus.Common;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Logging;
using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Traces.MVC;
using SuperKingdom.Classes;
using SuperKingdom.Helpers;
using SuperKingdom.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace SuperKingdom.Controllers
{
    public class PaymentDAController : LocalizeController
    {

        public IConnectix.Bonus.Front.UI.BonusApplication bonusApplication = new IConnectix.Bonus.Front.UI.BonusApplication();

        public PaymentManager PaymentManager { get; set; }

        public MemberManager MemberManager { get; set; }

        public TransferManager TransferManager { get; set; }

        public VendorAccountManager VendorAccountManager { get; set; }

        public ApplicationUserManager UserManager { get; private set; }

        public ILogger Logger { get; set; }

        public ISiteCoordinator SiteCoodinator { get; set; }

        public IMessageManager MessageManager { get; set; }



        public PaymentDAController(PaymentManager paymentManager, ILogger logger, MemberManager memberManager, TransferManager transferManager, VendorAccountManager vendorAccountManager, ISiteCoordinator siteCoodinator, ApplicationUserManager userManager,MessageManager messageManager)
        {
            this.TransferManager = transferManager;
            this.MemberManager = memberManager;
            this.PaymentManager = paymentManager;
            this.VendorAccountManager = vendorAccountManager;
            this.SiteCoodinator = siteCoodinator;
            this.UserManager = userManager;
            this.MessageManager = messageManager;
        }

        #region "Withdraw"

        [HttpPost]
        public ActionResult WithdrawChecking(Member member, decimal Amount)
        {
            bool Available = true;

            var balances = member.MemberBalances.GetViewableAccountMemberBalances();
            decimal totalBalance = balances.FirstOrDefault(c => c.VendorAccountName == "MAIN").Amount;
            string result = string.Empty;
            //BalanceChecking
            if (Amount > totalBalance)
            {
                Available = false;
            }
            //Pending Transaction Checking
            bool IsExistsPendingTransaction = this.PaymentManager.PaymentRepository.PendingPaymentExist(member, false, 1, null, null);
            if (!IsExistsPendingTransaction)
            {
                Available = false;
            }
            return Json(Available);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PG_W_BankAcc(Member member, PG_W_BankAccModel model)
        {
            bool IsSuccess = false;
            string Message = Views.Member.Resources.AddBankAccounts_cshtml.resultMsg_CreateFail;
            if (ModelState.IsValid)
            {
                var bankAccount = new MemberBankAccount()
                {
                    AccountName = member.FullName,
                    AccountNumber = model.AccountNumber,
                    CurrencyCode = member.CurrencyCode,
                    BankCode = model.BankName,
                    City = "",
                    State = "",
                    Branch = model.Address,
                    MemberID = member.ID,
                    Disabled = false

                };
                var Result = this.MemberManager.CreateMemberBankAccount(bankAccount);

                if (Result.Success)
                {
                    IsSuccess = true;
                    Message = Views.Member.Resources.AddBankAccounts_cshtml.resultMsg_CreateSuccess;
                }
                else
                {
                    Message = Views.Member.Resources.AddBankAccounts_cshtml.resultMsg_CreateFail;
                }
              
            }
            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new { result = IsSuccess, message = Message, redirectUI = EnumValue.MenuID.PG_W_BankAcc.ToString() }
            };
        }
       
        #endregion

        #region "Transfer"
        [MemberActionTrace("Member Transfer Post")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PG_T_Transfer(Member member, PG_T_TransferModel model, VendorAccount vendorGameAccount,int? bonusGroup)
        {
            bool IsSuccess = false;
            string Message = SuperKingdom.Models.Resources.PaymentViewModelResource.TransferFail +" : "  +SuperKingdom.Models.Resources.PaymentViewModelResource.friendlyLiveChatMsg;
            try
            {
                VendorAccount MainWallet = VendorAccountManager.GetMemberTransferableVendorAccount("MAIN");
                bonusGroup = bonusGroup == 0 ? null : bonusGroup;
                //Checking Bonus FundIN
                if (model.TransferMode == 1 && bonusGroup != null)
                {
                    //Check One Account One Running Bonus
                    IConnectix.Bonus.Common.BonusResult bonusResult = bonusApplication.OneAccountOneRunningBonus(member.ID, vendorGameAccount.Name);
                    if (bonusResult == BonusResult.Fail)
                    {
                        return new JsonResult()
                        {
                            JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                            Data = new { result = IsSuccess, message = Views.Bonus.Resources.BonusResource.errorMessage_OneAccountOneRunningBonus, redirectUI = "" }
                        };
                    }
                    //Check MinAccept
                    DataTable dtBonusResult = bonusApplication.BonusListing(member.ID, member.SiteName, vendorGameAccount.Name, member.CurrencyCode, CultureHelper.GetCurrentCulture());
                    var ListBonus = dtBonusResult.Select("BonusRuleID=" + bonusGroup).ToList();
                    if (ListBonus.Count() > 0)
                    {
                        if (Convert.ToDecimal(ListBonus[0]["MinAccept"]) > model.Amount)
                        {
                            return new JsonResult()
                            {
                                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                                Data = new { result = IsSuccess, message = string.Format(Views.Bonus.Resources.BonusResource.ResourceManager.GetString("errorMessage_MinAcceptAmountBonus"), Convert.ToDecimal(ListBonus[0]["MinAccept"])), redirectUI = "" }
                            };
                        }
                    }
                    if (ListBonus.Count() == 0)
                    {
                        return new JsonResult()
                        {
                            JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                            Data = new { result = IsSuccess, message = "花红不存在！", redirectUI = "" }
                        };
                    }

                }
                //Checking Bonus FundOut
                if (model.TransferMode == 2)
                {
                    //Check RunningBonus Exist Deny Wallet FundOut
                    IConnectix.Bonus.Common.BonusResult bonusResult = bonusApplication.OneAccountOneRunningBonus(member.ID, vendorGameAccount.Name);
                    if (bonusResult == BonusResult.Fail)
                    {
                         return new JsonResult()
                            {
                                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                                Data = new { result = IsSuccess, message = SuperKingdom.Models.Resources.BalanceTransferViewModelResource.Validation_CheckRunningBonusExistDenyWalletFundOut, redirectUI = "" }
                            };
                       
                    }
                }
                //Allow Decimal Checking
                if (!vendorGameAccount.AllowDecimal ?? true)
                {
                    if ((model.Amount % 1) != 0)
                    {
                        Message = SuperKingdom.Models.Resources.PaymentViewModelResource.TransferFail + "：不允许小数点金额。";
                        return new JsonResult()
                        {
                            JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                            Data = new { result = IsSuccess, message = Message, redirectUI = "" }
                        };
                    }
                }
                //Main Wallet to Vendor Account Wallet
                if (model.TransferMode == 1)
                {
                    var result = this.TransferManager.Transfer(member, MainWallet, vendorGameAccount, model.Amount);
                    IsSuccess = result.Success;
                    if (IsSuccess)
                        Message = SuperKingdom.Models.Resources.PaymentViewModelResource.TransferSuccess;
                    else
                        result.Exception.LogIt("FundIn:" + vendorGameAccount.VendorCode + result.ValidationResults.ToList()[0]);
                    this.RecordTransferIP();
                   
                }
                //Vendor Account Wallet to Main Wallet
                if (model.TransferMode == 2)
                {
                    var result = this.TransferManager.Transfer(member, vendorGameAccount, MainWallet, model.Amount);
                    IsSuccess = result.Success;
                    if (IsSuccess)
                        Message = SuperKingdom.Models.Resources.PaymentViewModelResource.TransferSuccess;
                    else
                        result.Exception.LogIt("FundOut:" + vendorGameAccount.VendorCode + result.ValidationResults.ToList()[0]);
                    this.RecordTransferIP();
                }
                //If Transfer Success apply bonus 
                if (IsSuccess && bonusGroup != null)
                {
                    BonusResult bonusResult = bonusApplication.ApplyMemberBonus(member.ID, member.SiteName, member.CurrencyCode, bonusGroup ?? 0, model.Amount, vendorGameAccount.VendorCode, true);
                    if (bonusResult == BonusResult.Success)
                        Message = Message + " : 申请花红成功.";
                    else
                        Message = Message + " : 申请花红失败.";
                }
            }
            catch (Exception ex)
            {
                ex.LogIt();
            }
            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new { result = IsSuccess, message = Message, redirectUI = EnumValue.MenuID.PG_T_Transfer.ToString() }
            };
        }

        #endregion
       
        #region "Deposit"
        [MemberActionTrace("Member Offline Deposit Post")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PG_D_Offline(Member member, PG_D_OfflineModel model)
        {
            Session["DepositAmount"] = null;
            Session["ReceiverAccountName"] = null;
            Session["ReceiverAccountNumber"] = null;
            Session["DepositReceiverBankCodeName"] = null;
            Session["DepositReceiverBranch"] = null;
            Session["DepositReceiverState"] = null;
            Session["DepositName"] = null;
            Session["DepositDateTime"] = null;
            Session["DepositAtLocation"] = null;
            Session["DepositBankID"] = null;
            Session["DepositMethod"] = null;
            Session["VerificationCode"] = null;
            bool IsSuccess = true;
            string Message = "";
            string RedirectUI = EnumValue.MenuID.PG_D_Offline_Verify.ToString();
            string verificationCode = PaymentManager.OfflineDepositRepository.GetVerificationCode(member, Convert.ToInt32(model.DepositBank), model.Amount);
            DateTime DepositDate = DateTime.Now;
            string DepositAddress = "";
            if (model.DepositMethod == "ATMCashDeposit")
            {
                DepositDate = Convert.ToDateTime(model.DepositDate + " " + model.DepositHour + ":" + model.DepositMin + ":" + model.DepositSec);
                DepositAddress = model.DepositAddress;
            }
            var ReceiverBankAccount = PaymentManager.GetOfflineDepositBankAccounts(member.ID, this.SiteCoodinator.GetSiteName()).Where(x => x.ID == Convert.ToInt32(model.DepositBank)).SingleOrDefault();
            //var result = PaymentManager.SaveOfflineDeposit(member, model.DepositMethod,
            //     Convert.ToInt32(model.DepositBank), model.Amount, model.DepositName, verificationCode, DepositDate, DepositAddress, this.HttpContext.ApplicationInstance.Context);
            Session["DepositAmount"] = model.Amount;
            Session["ReceiverAccountName"] = ReceiverBankAccount.AccountName;
            Session["ReceiverAccountNumber"] = ReceiverBankAccount.AccountNumber;
            Session["DepositReceiverBankCodeName"] = ReceiverBankAccount.BankNameNumber;
            Session["DepositReceiverBranch"] = ReceiverBankAccount.Branch;
            Session["DepositReceiverState"] = ReceiverBankAccount.Province;
            Session["DepositName"] = model.DepositName;
            Session["DepositDateTime"] = DepositDate.ToString("yyyy-MM-dd HH:mm:ss");
            Session["DepositAtLocation"] = model.DepositAddress;
            Session["DepositBankID"] = model.DepositBank;
            Session["DepositMethod"] = model.DepositMethod;
            Session["VerificationCode"] = verificationCode;
            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new { result = IsSuccess, message = Message, redirectUI = RedirectUI }
            };
        }

         [MemberActionTrace("Member Offline Verify Post")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult PG_D_Offline_Verify(Member member, string d_Method, decimal d_Amount, string d_ReceiverAccountNumber, string d_VCode, string d_DepositName, string d_DepositDate, string d_DepositAddress, string d_DepositBankID)
        {
            bool IsSuccess = false;
            string Message = "";
            string RedirectUI = "";
            if (Session["VerificationCode"].ToString() != d_VCode || Convert.ToDecimal(Session["DepositAmount"]) != d_Amount)
            {
                Message = SuperKingdom.Models.Resources.PaymentViewModelResource.DepositFail +":"+"参数提交核对失败！";
                RedirectUI = EnumValue.MenuID.PG_D_Offline.ToString();
                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new { result = IsSuccess, message = Message, redirectUI = RedirectUI }
                };
            }
            DateTime DepositDate = Convert.ToDateTime(d_DepositDate);
            string DepositAddress = d_DepositAddress;

            var ReceiverBankAccount = PaymentManager.GetOfflineDepositBankAccounts(member.ID, this.SiteCoodinator.GetSiteName()).Where(x => x.ID == Convert.ToInt32(d_DepositBankID)).SingleOrDefault();
            var result = PaymentManager.SaveOfflineDeposit(member, d_Method,
                 Convert.ToInt32(d_DepositBankID), d_Amount, d_DepositName, d_VCode, DepositDate, DepositAddress, this.HttpContext.ApplicationInstance.Context);
            if (result.Success)
            {
                IsSuccess = result.Success;
                Message = SuperKingdom.Models.Resources.PaymentViewModelResource.DepositSuccess;
                RedirectUI = EnumValue.MenuID.PG_D_Offline.ToString();
                Session["DepositAmount"] = null;
                Session["ReceiverAccountName"] = null;
                Session["ReceiverAccountNumber"] = null;
                Session["DepositReceiverBankCodeName"] = null;
                Session["DepositReceiverBranch"] = null;
                Session["DepositReceiverState"] = null;
                Session["DepositName"] = null;
                Session["DepositDateTime"] = null;
                Session["DepositAtLocation"] = null;
                Session["DepositBankID"] = null;
                Session["DepositMethod"] = null;
                Session["VerificationCode"] = null;
            }
            else
            {
                Message = SuperKingdom.Models.Resources.PaymentViewModelResource.DepositFail;
            }

            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new { result = IsSuccess, message = Message, redirectUI = RedirectUI }
            };
        }
        #endregion

        #region "Profile"
        [MemberActionTrace("Member Change Password Post")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> PG_P_ChangePwd(Member member,PG_P_ChangePwdModel model)
        {
            bool IsSuccess = false;
            string Message = "";
            string RedirectUI = "";
            var memberDetail = this.MemberManager.GetMember(member.Code);
            var user = await this.UserManager.FindByNameAsync(member.Code);
            //Checking
            if (user == null)
            {
                Message = SuperKingdom.Models.Resources.PaymentViewModelResource.ChgPwdFail;
                return new JsonResult()
                {
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                    Data = new { result = IsSuccess, message = Message, redirectUI = RedirectUI }
                };
            }

            var operate = await this.UserManager.ChangePasswordAsync(user.Id.ToString(), model.OldPassword, model.NewPassword);

            if (operate.Succeeded)
            {
                // Store Member Password to Member Table.
                member.Password = model.NewPassword;
                this.MemberManager.UpdateMember(member);

                IsSuccess = operate.Succeeded;
                Message = SuperKingdom.Models.Resources.PaymentViewModelResource.ChgPwdSuccess;
                RedirectUI = EnumValue.MenuID.PG_P_ChangePwd.ToString();
            }
            else
            {
                Message = SuperKingdom.Models.Resources.PaymentViewModelResource.ChgPwdFail;//result.Errors.ToList()[0].ToString();
            }
          
            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new { result = IsSuccess, message = Message, redirectUI = RedirectUI }
            };
        }

        [HttpPost]
        public JsonResult PG_P_MsgCenter(Member member, int messageID)
        {
            bool IsSuccess = false;
            var culture = this.SiteCoodinator.GetCurrenctCulture();
            var message = this.MessageManager.GetSiteMessage(messageID);
            if (message.Details != null)
            {
                IsSuccess = true;
            }
            return new JsonResult()
            {
                JsonRequestBehavior = JsonRequestBehavior.AllowGet,
                Data = new { Success = IsSuccess, Content = message.Details, Title = message.Title }
            };
        }
       
        #endregion
    }
}