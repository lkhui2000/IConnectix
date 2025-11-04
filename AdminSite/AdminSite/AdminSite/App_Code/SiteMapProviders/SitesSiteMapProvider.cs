using DataModels.GameCenterModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.Routing;

namespace SiteMapProviders
{
    public class SitesSiteMapProvider : AbstractSiteMapProvider
    {
        public override SimpleSiteMap GetSiteMap()
        {
            var table = Global.MetaModels["GameCenter"].GetTable("Sites");
            var rootTitle = "fa fa-sitemap | " + table.DisplayName;

            var root = new SimpleSiteMap() { Title = rootTitle, Roles = new String[] { }, URL = null, Childs = new List<SimpleSiteMap>() };

            this.FillUpRootSiteMap(root);

            return root;
        }

        private void FillUpRootSiteMap(SimpleSiteMap root)
        {
            var site = Global.MetaModels["GameCenter"].GetTable("Sites");
            var fundIn = Global.MetaModels["GameCenter"].GetTable("FundInPayment");
            var fundOut = Global.MetaModels["GameCenter"].GetTable("FundOutPayment");
            var member = Global.MetaModels["GameCenter"].GetTable("Members");
            var history = Global.MetaModels["GameCenter"].GetTable("BetHistories");
            var adjust = Global.MetaModels["GameCenter"].GetTable("Adjustments");
            var rebate = Global.MetaModels["GameCenter"].GetTable("Rebates");
            var transfer = Global.MetaModels["GameCenter"].GetTable("MemberTransfers");
            var bankAccount = Global.MetaModels["GameCenter"].GetTable("PaymentFundOutBankAccounts");

            var balance = Global.MetaModels["GameCenter"].GetTable("MemberBalanceTransactions");

            var db = new BackOfficeGameCenterDataContext();

            //var vendorModels = Global.MetaModels.Where(x => x.Key.StartsWith("Vendor")).ToList();
            //vendorModels.ToList().ForEach()

            root.Childs = db.Sites.ToList().ConvertAll(x =>
            {
                //x.VendorAccounts.Where(z=>z.VendorCode!="HOST")
                var uid = Guid.NewGuid().ToString();
                return new SimpleSiteMap()
                {
                    Title = site.GetDisplayString(x),
                    URL = site.GetActionPath(PageAction.Details, x),

                    Childs = new List<SimpleSiteMap>() { 
                        new SimpleSiteMap(){
                            Title = member.DisplayName,
                            URL = member.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }),
                            Roles = new string[]{Authorizations.Admin_Site_Member_EditMemberAffiliateCode, Authorizations.Admin_Site_Member_EditMemberEmail, Authorizations.Admin_Site_Member_EditMemberFields, Authorizations.Admin_Site_Member_EditMemberIsTester, Authorizations.Admin_Site_Member_ViewMember}
                        }, 
                        new SimpleSiteMap(){
                            Title = transfer.DisplayName,
                            URL = transfer.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }), 
                            Roles = new string[]{ Authorizations.Admin_Site_MemberTransfer_ViewMemberTransfer}
                        }, 
                        new SimpleSiteMap(){
                            Title = fundIn.DisplayName,
                            URL = fundIn.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }),
                            Roles = new string[]{ Authorizations.Admin_Site_FundInPayment_AfterApproveRejectFundInPayment, Authorizations.Admin_Site_FundInPayment_ApproveRejectFundInPayment, Authorizations.Admin_Site_FundInPayment_ViewFundInPayment}
                        },
                        new SimpleSiteMap(){
                            Title = fundOut.DisplayName,
                            URL = fundOut.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }), 
                            Roles = new string[]{ Authorizations.Admin_Site_FundOutPayment_AfterApproveRejectFundOutPayment, Authorizations.Admin_Site_FundOutPayment_ApproveRejectFundOutPayment, Authorizations.Admin_Site_FundOutPayment_ViewFundOutPayment},
                            Childs  = new SimpleSiteMap[]
                            {
                                new SimpleSiteMap(){
                                    Title = bankAccount.DisplayName,
                                    URL = bankAccount.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }),
                                    Roles = new string[]{ Authorizations.Admin_Site_FundOutPayment_FundOutBankAccount_ViewCreateEditFundOutBankAccounts, Authorizations.Admin_Site_FundOutPayment_FundOutBankAccount_ViewFundOutBankAccounts}
                                } 
                            }
                        },  
                        new SimpleSiteMap(){
                            Title = adjust.DisplayName,
                            URL = adjust.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }), 
                            Roles = new string[]{Authorizations.Admin_Site_Adjustment_ViewAdjustment, Authorizations.Admin_Site_Adjustment_CreateAdjustment, Authorizations.Admin_Site_Adjustment_ApproveRejectAdjustment}
                        },  
                        new SimpleSiteMap(){
                            Title = balance.DisplayName,
                            URL = balance.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }), 
                            Roles = new string[]{ Authorizations.Admin_Site_MemberBalanceTransaction_ViewMemberBalanceTransaction}
                        },  
                        new SimpleSiteMap(){
                            Title = rebate.DisplayName,
                            URL = rebate.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }),
                            Roles = new string[]{ Authorizations.Admin_Site_Rebate_ViewRebate, Authorizations.Admin_Site_Rebate_ViewCreateEditRebate}
                        },
                        new SimpleSiteMap(){
                            Title = history.DisplayName,
                            URL = history.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", x.Name } }), 
                            Roles = new string[]{ Authorizations.Admin_Site_BetHistory_ViewBetHistory },
                            Childs = new SimpleSiteMap[]
                            {
                                //new SimpleSiteMap(){ 
                                //    Title=Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetCasinoDetails").DisplayName, 
                                //    URL= Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetCasinoDetails").ListActionPath +"?u=" + uid
                                //}, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetDetails").DisplayName, 
                                    URL= Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetDetails").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetHorseDetails").DisplayName, 
                                    URL= Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetHorseDetails").ListActionPath +"?u=" + uid
                                }, 
                                //new SimpleSiteMap(){ 
                                //    Title=Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetLiveCasinoDetails").DisplayName, 
                                //    URL= Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetLiveCasinoDetails").ListActionPath +"?u=" + uid
                                //}, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetNumberDetails").DisplayName, 
                                    URL= Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetNumberDetails").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetVirtualSportDetails").DisplayName, 
                                    URL= Global.MetaModels["VendorIBC"].GetTable("BetHistoryBetVirtualSportDetails").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorPT"].GetTable("BettingRecords").DisplayName, 
                                    URL= Global.MetaModels["VendorPT"].GetTable("BettingRecords").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorAG"].GetTable("BetRecords").DisplayName, 
                                    URL= Global.MetaModels["VendorAG"].GetTable("BetRecords").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorAG"].GetTable("EGamesBetRecords").DisplayName, 
                                    URL= Global.MetaModels["VendorAG"].GetTable("EGamesBetRecords").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorASG"].GetTable("BetHistories").DisplayName, 
                                    URL= Global.MetaModels["VendorASG"].GetTable("BetHistories").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorW88"].GetTable("BetHistoryLiveCasinoes").DisplayName, 
                                    URL= Global.MetaModels["VendorW88"].GetTable("BetHistoryLiveCasinoes").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorW88"].GetTable("BetHistorySlots").DisplayName, 
                                    URL= Global.MetaModels["VendorW88"].GetTable("BetHistorySlots").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorW88K"].GetTable("W88KBetHistories").DisplayName, 
                                    URL= Global.MetaModels["VendorW88K"].GetTable("W88KBetHistories").ListActionPath +"?u=" + uid
                                },
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorIMSPORT"].GetTable("IMSPORTBetHistories").DisplayName, 
                                    URL= Global.MetaModels["VendorIMSPORT"].GetTable("IMSPORTBetHistories").ListActionPath +"?u=" + uid
                                },
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorIMKENO"].GetTable("IMKENOBetHistories").DisplayName, 
                                    URL= Global.MetaModels["VendorIMKENO"].GetTable("IMKENOBetHistories").ListActionPath +"?u=" + uid
                                },
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorIMSLOT"].GetTable("IMSLOTBettingRecords").DisplayName, 
                                    URL= Global.MetaModels["VendorIMSLOT"].GetTable("IMSLOTBettingRecords").ListActionPath +"?u=" + uid
                                },
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorBM"].GetTable("BMBetHistory_Lottery").DisplayName, 
                                    URL= Global.MetaModels["VendorBM"].GetTable("BMBetHistory_Lottery").ListActionPath +"?u=" + uid
                                }, 
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorBM1"].GetTable("BM1BetHistory_Lottery").DisplayName, 
                                    URL= Global.MetaModels["VendorBM1"].GetTable("BM1BetHistory_Lottery").ListActionPath +"?u=" + uid
                                },  
                                new SimpleSiteMap(){ 
                                    Title=Global.MetaModels["VendorBMC"].GetTable("BMCCasino_BetHistory").DisplayName, 
                                    URL= Global.MetaModels["VendorBMC"].GetTable("BMCCasino_BetHistory").ListActionPath +"?u=" + uid
                                },  
                            }
                        },  

                    }
                };
            });

        }
    }







}
