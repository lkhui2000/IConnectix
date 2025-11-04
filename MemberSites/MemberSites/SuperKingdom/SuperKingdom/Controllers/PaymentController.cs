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
    public class PaymentController : LocalizeController
    {
        public PaymentManager PaymentManager { get; set; }

        public MemberManager MemberManager { get; set; }

        public TransferManager TransferManager { get; set; }

        public VendorAccountManager VendorAccountManager { get; set; }

        public ILogger Logger { get; set; }

        public ISiteCoordinator SiteCoodinator { get; set; }

        public IMessageManager MessageManager { get; set; }

        public IConnectix.Bonus.Front.UI.BonusApplication bonusApplication = new IConnectix.Bonus.Front.UI.BonusApplication();

        public PaymentController(PaymentManager paymentManager, ILogger logger, MemberManager memberManager, TransferManager transferManager, VendorAccountManager VendorAccountManager, ISiteCoordinator siteCoodinator, MessageManager messageManager)
        {
            this.TransferManager = transferManager;
            this.MemberManager = memberManager;
            this.PaymentManager = paymentManager;
            this.VendorAccountManager = VendorAccountManager;
            this.SiteCoodinator = siteCoodinator;
            this.MessageManager = messageManager;
        }

        #region "View Page Load"

        #region "MainPage & MenuControlling"

        [Authorize]
        public ActionResult PaymentGateway(Member member)
        {
            return View();
        }

        [Authorize]
        public ActionResult PaymentMenuTab(Member member)
        {
            return View();
        }

        [Authorize]
        public PartialViewResult PaymentSubMenuTab(string paymentType, int menuID, Member member)
        {
            List<PaymentSubMenuTabModel> ListMenu = new List<PaymentSubMenuTabModel>();

            switch (paymentType.ToLower())
            {
                case "deposit":
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_D_Online.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_D_Online });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_D_Offline.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_D_Offline });
                    break;

                case "withdrawal":
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_W_Withdrawal.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_W_Withdrawal });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_W_BankAcc.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_W_BankAcc });
                    break;

                case "transfer":
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_T_Transfer.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_T_Transfer });
                    break;

                case "history":
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_H_Deposit.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_H_Deposit });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_H_Withdrawal.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_H_Withdrawal });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_H_Transfer.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_H_Transfer });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_H_MainWallet.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_H_MainWallet });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_H_Adjustment.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_H_Adjustment });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_H_Bonus.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_H_Bonus });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_H_Rebate.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_H_Rebate });
                    break;

                case "profile":
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_P_Detail.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_P_Detail });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_P_ChangePwd.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_P_ChangePwd });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_P_MsgCenter.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_P_MsgCenter });
                    break;

                case "royaltypayout":
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_RP_Main.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_RP_Main });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_RP_Bonus.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_RP_Bonus });
                    break;

                default:
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_D_Online.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_D_Online });
                    ListMenu.Add(new PaymentSubMenuTabModel { Text = EnumValue.MenuID.PG_D_Offline.ToEnumDescription(), Value = (int)EnumValue.MenuID.PG_D_Offline });
                    break;
            }
            var UpdateList = ListMenu.Where(d => d.Value == menuID).FirstOrDefault();
            if (UpdateList != null) UpdateList.Class = "on";
            ViewData["ListSubMenu"] = ListMenu;

            return PartialView();
        }

        [Authorize]
        public PartialViewResult PaymentWalletList(Member member)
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

        [Authorize]
        public ActionResult PaymentRedirect(string menuID)
        {
            EnumValue.MenuID Menu = (EnumValue.MenuID)Enum.ToObject(typeof(EnumValue.MenuID), Convert.ToInt32(menuID));
            return RedirectToAction(Menu.ToString());
        }

        #endregion "MainPage & MenuControlling"

        #region "Deposit Tab"

        [MemberActionTrace("Member Promo Visit")]
        [Authorize]
        public PartialViewResult PG_D_Promo(Member member)
        {
            return PartialView();
        }

        [MemberActionTrace("Member Online Deposit")]
        [Authorize]
        public PartialViewResult PG_D_Online(Member member)
        {
            ViewBag.ActionName = "Submit";
            ViewBag.ControllerName = "FundIn";
            ViewBag.Currency = member.Currency.GetCultureName();

            ViewBag.Banks = this.PaymentManager.GetAvailableBanks(member, true, "Pay365").ToList().ConvertAll(x => new SelectListItem()
            {
                Value = x.Code,
                Text = x.ToString()
            });

            return PartialView();
        }

        [MemberActionTrace("Member Offline Deposit Verify")]
        [Authorize]
        public PartialViewResult PG_D_Offline_Verify(Member member)
        {
            ViewData["DepositAmount"] = Session["DepositAmount"];
            ViewData["ReceiverAccountName"] = Session["ReceiverAccountName"];
            ViewData["ReceiverAccountNumber"] = Session["ReceiverAccountNumber"];
            ViewData["VCode"] = Session["VerificationCode"];
            ViewData["DepositReceiverBankCodeName"] = Session["DepositReceiverBankCodeName"];
            ViewData["DepositReceiverBranch"] = Session["DepositReceiverBranch"];
            ViewData["DepositReceiverState"] = Session["DepositReceiverState"];
            ViewData["DepositName"] = Session["DepositName"];
            ViewData["DepositDateTime"] = Session["DepositDateTime"];
            ViewData["DepositAtLocation"] = Session["DepositAtLocation"];
            ViewData["DepositBankID"] = Session["DepositBankID"];
            ViewData["DepositMethod"] = Session["DepositMethod"];
            return PartialView();
        }

        [MemberActionTrace("Member Offline Deposit")]
        [Authorize]
        public PartialViewResult PG_D_Offline(Member member)
        {
            ViewBag.DepositMethod = PaymentManager.GetOfflineDepositMethodOptions().ToList().ConvertAll(x => new SelectListItem()
            {
                Value = x.Code,
                Text = x.GetCultureName()
            });
            ViewBag.DepositBank = PaymentManager.GetOfflineDepositBankAccounts(member.ID, this.SiteCoodinator.GetSiteName()).ToList().ConvertAll(x => new SelectListItem
            {
                Value = x.ID.ToString(),
                Text = x.BankNameNumber
            });

            return PartialView();
        }

        #endregion "Deposit Tab"

        #region "Withdrawal Tab"

        [MemberActionTrace("Member Withdraw")]
        [Authorize]
        public PartialViewResult PG_W_Withdrawal(Member member)
        {
            ViewBag.ActionName = "Submit";
            ViewBag.ControllerName = "FundOut";
            ViewBag.Currency = member.Currency.GetCultureName();
            ViewBag.NoValue = false;
            ViewBag.MemberBankAccounts = member.MemberBankAccounts.ToList().ConvertAll(x => new SelectListItem()
            {
                Value = x.ID.ToString(),
                Text = x.Bank.GetCultureName() + " - " + x.AccountNumber
            });

            var balances = member.MemberBalances.GetViewableAccountMemberBalances();
            decimal totalBalance = balances.FirstOrDefault(c => c.VendorAccountName == "MAIN").Amount;
            if (totalBalance <= 0)
            {
                ViewBag.NoValue = true;
            }
            ViewData["MinValue"] = 100;
            ViewData["MaxValue"] = 50000;
            return PartialView();
        }

        [MemberActionTrace("Member Bank Account Visit")]
        [Authorize]
        public PartialViewResult PG_W_BankAcc(Member member)
        {
            var BankDetail = new PG_W_BankAccModel()
            {
                AccountName = member.FullName
            };
            ViewBag.BankList = this.PaymentManager
               .GetBanks(member.CurrencyCode)
               .ToList()
               .ConvertAll(x => new SelectListItem()
               {
                   Value = x.Code,
                   Text = x.ToString()
               });
            return PartialView(BankDetail);
        }

        [MemberActionTrace("Member Bank Account List Visit")]
        [Authorize]
        public PartialViewResult PG_W_BankAcc_List(Member member)
        {
            var bankAccounts = member.MemberBankAccounts.ToList().ConvertAll(x => new PG_W_BankAcc_ListViewModel()
            {
                BankName = x.Bank.GetCultureName(),
                AccountName = x.AccountName,
                AccountNumber = x.AccountNumber,
                Address = x.Branch,
                Status = x.Disabled == true ? "联络客服" : "正常"
            });
            return PartialView(bankAccounts);
        }

        #endregion "Withdrawal Tab"

        #region "Transfer Tab"

        [MemberActionTrace("Member Transfer Visit")]
        [Authorize]
        public async Task<PartialViewResult> PG_T_Transfer(Member member)
        {
            #region "Setup Vendor Account List"

            var balances = member.MemberBalances.GetTransferableAccountMemberBalances();
            var result = await this.TransferManager.GetTransferableAccountMemberBalancesAsync(member, true);
            bool DefaultActive = false;
            if (result.Success)
            {
                balances = result.Return;
                balances = balances.Where(x => (x.VendorAccount.Active ?? DefaultActive) == true).ToList();
            }
            var OrderVendorWalletCode = new string[] { "HOST", "IBC", "AG", "AGS", "PT", "W88" };

            var u = OrderVendorWalletCode.Union(balances.Select(item => item.VendorAccount.VendorCode));
            var OrderBalances = u.Join(balances, o => o, item => item.VendorAccount.VendorCode, (o, item) => item);

            ViewBag.VendorAccountList = OrderBalances.Where(x => x.VendorAccount.VendorCode != "HOST").ToList().ConvertAll(x => new BalanceViewModel()
            {
                Balance = x.Amount,
                CurrencyCode = x.CurrencyCode,
                VendorAccountName = x.VendorAccountName,
                VendorAccountSiteMappingName = Resources.VendorAccountNameSiteMappingResource.ResourceManager.GetString(x.VendorAccountName)
            });

            #endregion "Setup Vendor Account List"

            #region "Setup Transfer Mode List"

            List<SelectListItem> ListTransferMode = new List<SelectListItem>();
            ListTransferMode.Add(new SelectListItem { Text = "主账户转入游戏账户", Value = "1" });
            ListTransferMode.Add(new SelectListItem { Text = "游戏账户转入主账户", Value = "2" });
            ViewBag.TransferMode = ListTransferMode;

            #endregion "Setup Transfer Mode List"

            return PartialView();
        }

        #endregion "Transfer Tab"

        #region "History Tab"

        [MemberActionTrace("Member Deposit History Visit")]
        [Authorize]
        public PartialViewResult PG_H_Deposit(Member member)
        {
            DateTime dFrom = DateTime.Today.AddMonths(-3);
            DateTime dTo = DateTime.Today.AddDays(1);

            ViewBag.History = this.PaymentManager.GetPayments(member, true, dFrom, dTo).OrderByDescending(x => x.CreatedDate).ToList();
            return PartialView();
        }

        [MemberActionTrace("Member Withdrawal History Visit")]
        [Authorize]
        public PartialViewResult PG_H_Withdrawal(Member member)
        {
            DateTime dFrom = DateTime.Today.AddMonths(-3);
            DateTime dTo = DateTime.Today.AddDays(1);

            ViewBag.History = this.PaymentManager.GetPayments(member, false, dFrom, dTo).OrderByDescending(x => x.CreatedDate).ToList();

            return PartialView();
        }

        [MemberActionTrace("Member Transfer History Visit")]
        [Authorize]
        public PartialViewResult PG_H_Transfer(Member member)
        {
            DateTime dFrom = DateTime.Today.AddMonths(-3);
            DateTime dTo = DateTime.Today.AddDays(1);

            ViewBag.History = this.TransferManager.MemberTransferRepository.GetMemberTransfers(member, dFrom, dTo).ToList();
            return PartialView();
        }

        [MemberActionTrace("Member MainWallet History Visit")]
        [Authorize]
        public PartialViewResult PG_H_MainWallet(Member member)
        {
            DateTime dFrom = DateTime.Today.AddMonths(-3);
            DateTime dTo = DateTime.Today.AddDays(1);

            ViewBag.History = this.TransferManager.MemberBalanceRepository.GetMemberBalanceTransactions(member, dFrom, dTo, "MAIN").OrderByDescending(a => a.ID).ToList();
            return PartialView();
        }

        [MemberActionTrace("Member Adjustment History Visit")]
        [Authorize]
        public PartialViewResult PG_H_Adjustment(Member member)
        {
            DateTime dFrom = DateTime.Today.AddMonths(-3);
            DateTime dTo = DateTime.Today.AddDays(1);

            ViewBag.History = this.TransferManager.AdjustmentRepository.GetAdjustments(member.ID, dFrom, dTo).ToList();
            return PartialView();
        }

        [MemberActionTrace("Member Bonus History Visit")]
        [Authorize]
        public PartialViewResult PG_H_Bonus(Member member)
        {
            DateTime dFrom = DateTime.Today.AddMonths(-3);
            DateTime dTo = DateTime.Today.AddDays(1);

            try
            {
                DataTable dtMemberBonusHistory = bonusApplication.BonusHistory(member.ID, member.CurrencyCode, "",
                    dFrom, dTo, CultureHelper.GetCurrentCulture(), 0);

                List<MemberBonusHistoryModel> returnList = new List<MemberBonusHistoryModel>();

                if (dtMemberBonusHistory != null)
                    if (dtMemberBonusHistory.Rows.Count > 0)
                    {
                        foreach (DataRow row in dtMemberBonusHistory.Rows)
                        {
                            returnList.Add(
                                new MemberBonusHistoryModel
                                {
                                    BonusCategoryID = row["BonusCategoryID"].ToString(),
                                    PlayerBonusID = row["PlayerBonusID"].ToString(),
                                    BonusGiven = Convert.ToDecimal(row["BonusGiven"]).ToString("#0.00"),
                                    AppliedDate = Convert.ToDateTime(row["AppliedDate"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"),
                                    ReleaseTValue = row["ReleaseTValue"].ToString(),
                                    ReleaseType = row["ReleaseType"].ToString(),
                                    BonusReleaseTypeID = row["BonusReleaseTypeID"].ToString(),
                                    BonusRuleID = row["BonusRuleID"].ToString(),
                                    BonusStatusID = row["BonusStatusID"].ToString(),
                                    ExpiredDate = string.IsNullOrEmpty(row["ExpiredDate"].ToString()) ? row["ExpiredDate"].ToString() : Convert.ToDateTime(row["ExpiredDate"].ToString()).ToString("yyyy-MM-dd HH:mm:ss"),
                                    IsClaimable = Convert.ToBoolean(row["IsClaimable"].ToString()),
                                    ReleaseTypeValue = row["ReleaseTypeValue"].ToString(),
                                    Status = SuperKingdom.Views.Bonus.Resources.BonusResource.ResourceManager.GetString("lbl_MemberBonusStatus_" + row["BonusStatusID"].ToString()),
                                    UpdatedDate = row["UpdatedDate"].ToString(),
                                    BonusName = row["BonusName"].ToString(),
                                    IsCancelable = Convert.ToBoolean(row["IsCancelable"].ToString())
                                }
                            );
                        }
                        ViewBag.History = returnList.OrderByDescending(x => x.UpdatedDate).ToList();
                        return PartialView();
                    }
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.StackTrace);
            }
            return PartialView();
        }

        [MemberActionTrace("Member Rebate History Visit")]
        [Authorize]
        public PartialViewResult PG_H_Rebate(Member member)
        {
            DateTime dFrom = DateTime.Today.AddMonths(-3);
            DateTime dTo = DateTime.Today.AddDays(1);

            try
            {
                IConnectix.GameCenter.Ranking.RankingManager r = new IConnectix.GameCenter.Ranking.RankingManager();
                r.RankingRepository = new IConnectix.GameCenter.Ranking.Repositories.RankingRepository();
                List<IConnectix.GameCenter.Ranking.DataModel.Get_Rebate_Settle_DateRange_ByMemberID1_Result> RebateList = r.Get_Rebate_Settle_DateRange_ByMemberID1(member.ID, dFrom, dTo.AddDays(1));
                ViewBag.History = RebateList;
                return PartialView();
            }
            catch (Exception ex)
            {
                ex.LogIt(ex.StackTrace);
            }
            return PartialView();
        }

        [MemberActionTrace("Member RainnyDay History Visit")]
        [Authorize]
        public PartialViewResult PG_H_RainyDay(Member member)
        {
            return PartialView();
        }

        [MemberActionTrace("Member Invitation History Visit")]
        [Authorize]
        public PartialViewResult PG_H_Invitation(Member member)
        {
            return PartialView();
        }

        #endregion "History Tab"

        #region "Profile Tab"

        [MemberActionTrace("Member Profile Visit")]
        [Authorize]
        public PartialViewResult PG_P_Detail(Member member)
        {
            ViewData["IsVerifiedEmail"] = false;
            ViewData["IsVerifiedPhoneNo"] = false;
            ViewData["IsVerifiedWeChatID"] = false;
            if (member.EmailVerified ?? false)
                ViewData["IsVerifiedEmail"] = true;

            if (member.ContactNumberVerified ?? false)
                ViewData["IsVerifiedPhoneNo"] = true;

            if (member.WeChatVerified ?? false)
                ViewData["IsVerifiedWeChatID"] = true;

            string PhoneNo = member.ContactNumber ?? "";
            string WechatID = member.WeChat ?? "";
            var MemberData = new PG_P_DetailModel()
            {
                Username = member.Code,
                Fullname = member.FullName ?? "",
                RegisteredDate = string.Format("{0:yyyy-MM-dd HH:mm:ss}", member.CreatedDate),
                Email = member.Email,
                PhoneNo = PhoneNo == "" ? "请联络客服核对谢谢。" : ("********" + ((PhoneNo.Length < 4) ? PhoneNo : PhoneNo.Substring(PhoneNo.Length - 4))),
                //DOB = string.Format("{0:yyyy-MM-dd}", member.DOB),
                WechatID = WechatID == "" ? "请联络客服核对谢谢。" : ("********" + ((WechatID.Length < 4) ? WechatID : WechatID.Substring(WechatID.Length - 4)))
            };
            return PartialView(MemberData);
        }

        [MemberActionTrace("Member ChangePwd Visit")]
        [Authorize]
        public PartialViewResult PG_P_ChangePwd(Member member)
        {
            var MemberData = new PG_P_ChangePwdModel()
            {
                Username = member.Code
            };
            return PartialView(MemberData);
        }

        [MemberActionTrace("Member MsgCenter History Visit")]
        [Authorize]
        public PartialViewResult PG_P_MsgCenter(Member member, int pageIndex = 1, int pageSize = 10)
        {
            int totalPage = 0;
            var messages = this.MessageManager.GetSiteMessages(member,this.SiteCoodinator.GetCurrenctCulture(), out totalPage, pageSize, pageIndex);
            //var messages = this.MessageManager.GetFlattenMemberMessages(member, out totalPage, pageSize, pageIndex);
            //return View(new Tuple<int, int, int, IEnumerable<MemberMessage>>(pageSize, totalPage, pageIndex, messages));
            ViewBag.History = messages.ToList();
            return PartialView();
        }

        #endregion "Profile Tab"

        #region "Royalty Payout Tab"

        [MemberActionTrace("Member Main Royalty Payout Visit")]
        [Authorize]
        public PartialViewResult PG_RP_Main(Member member)
        {
            //MainWallet
            ViewBag.History = UICalculation.MainBalanceWallContentList(member);
            return PartialView();
        }

        [MemberActionTrace("Member Bonus Royalty Payout Visit")]
        [Authorize]
        public PartialViewResult PG_RP_Bonus(Member member)
        {
            //Bonus
            ViewBag.History = UICalculation.BonusBalanceWallContentList(member);
            return PartialView();
        }

        #endregion "Royalty Payout Tab"

        #endregion "View Page Load"

        #region "Update Action"

        [Authorize]
        [HttpGet]
        public JsonResult WithdrawCancel(Member member, long WithdrawID)
        {
            bool IsVerify = true;
            var result = PaymentManager.CancelFundOutPayment(WithdrawID);
            string execption = string.Empty;
            if (!result.Success)
            {
                foreach (var validationResult in result.ValidationResults)
                {
                    execption += "-" + validationResult.ErrorMessage + "<br/>";
                }
            }
            return Json(new { Success = result.Success, Messages = execption }, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpPost]
        public ActionResult UpdateVerifyDetail(Member member, WithdrawVerifyViewModel memberProfile)
        {
            if (memberProfile.FullName != null) { member.FullName = memberProfile.FullName; }

            //member.Email = memberProfile.Email;
            member.FullName = memberProfile.FullName;

            var Result = this.MemberManager.UpdateMember(member);

            if (Result.Success)
            {
                TempData["UpdateResult"] = Views.Member.Resources.ProfileDetails_cshtml.resultMsg_UpdatedSuccess + "请从新提款。";
            }
            else
            {
                TempData["UpdateResult"] = Views.Member.Resources.ProfileDetails_cshtml.resultMsg_UpdatedFail;
            }

            ////Return Model

            //memberProfile.Email = member.Email;
            //memberProfile.FullName = member.FullName;

            return RedirectToAction("Withdraw");
        }

        #endregion "Update Action"

        #region "Payment Checking Extension"

        [Authorize]
        [HttpGet]
        public JsonResult WithdrawCheckingVerify(Member member)
        {
            bool IsVerify = true;

            if (member.Email == null)
            {
                IsVerify = false;
                return Json(new { IsVerify = IsVerify }, JsonRequestBehavior.AllowGet);
            }
            if (string.IsNullOrEmpty(member.FullName))
            {
                IsVerify = false;
                IsVerify = false;
                return Json(new { IsVerify = IsVerify }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { IsVerify = IsVerify }, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpGet]
        public JsonResult BalanceCheckingWithdraw(Member member, decimal Amount)
        {
            bool Available = true;

            var balances = member.MemberBalances.GetViewableAccountMemberBalances();
            decimal totalBalance = balances.FirstOrDefault(c => c.VendorAccountName == "MAIN").Amount;
            string result = string.Empty;
            //BalanceChecking
            if (Amount > totalBalance)
            {
                Available = false;
                result = "余额不足";
                return Json(new { IsBalanceAvailable = Available, Status = result }, JsonRequestBehavior.AllowGet);
            }
            //Pending Transaction Checking
            bool IsExistsPendingTransaction = this.PaymentManager.PaymentRepository.PendingPaymentExist(member, false, 1, null, null);
            if (!IsExistsPendingTransaction)
            {
                Available = false;
                result = "您还有提款处理中，请检查交易记录，谢谢。";
                return Json(new { IsBalanceAvailable = Available, Status = result }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { IsBalanceAvailable = Available }, JsonRequestBehavior.AllowGet);
        }

        [Authorize]
        [HttpGet]
        public ActionResult WithdrawVerify(Member member)
        {
            ViewData["IsFullnameNull"] = false;
            if (string.IsNullOrEmpty(member.FullName))
                ViewData["IsFullnameNull"] = true;
            var memberProfile = new WithdrawVerifyViewModel()
            {
                Email = member.Email,
                FullName = member.FullName ?? "",
            };

            return PartialView(memberProfile);
        }

        private int GetAbleCancelStatus(string StatusTransaction, string PayType)
        {
            int StatusID = 0;
            if (PayType == "FundOut")
            {
                if (StatusTransaction == "Pending")
                {
                    StatusID = 1;
                }
            }
            return StatusID;
        }

        private string GetProductName(string accountName)
        {
            var d = new Func<string>(() =>
            {
                var s = Resources.VendorAccountNameSiteMappingResource.ResourceManager.GetString(accountName);
                return (string.IsNullOrEmpty(s)) ? accountName : s;
            });
            return d.GetCache(accountName);
        }

        #endregion "Payment Checking Extension"
    }
}