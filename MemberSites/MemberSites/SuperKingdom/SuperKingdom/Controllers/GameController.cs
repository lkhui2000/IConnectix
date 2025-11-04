using IConnectix.CommonLibrary.MVC;
using IConnectix.GameCenter;
using IConnectix.GameCenter.GameVendors.GP;
using IConnectix.GameCenter.GameVendors.IMSlot;
using IConnectix.GameCenter.GameVendors.PT;
using SuperKingdom.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AGReference = IConnectix.GameCenter.GameVendors.AG;

namespace SuperKingdom.Controllers
{
    public class GameController : LocalizeController
    {
        public ISiteCoordinator SiteCoordinator { get; set; }

        public GameController()
        {
        }

        public GameController(ISiteCoordinator siteCoodinator)
        {
            SiteCoordinator = siteCoodinator;
        }

        // GET: Game
        public ActionResult Index()
        {
            return RedirectToAction("PT", "Game");
        }

        public PartialViewResult GameShareTab()
        {
            return PartialView();
        }

        #region SLOT GAME PRODUCT MAIN VIEW

        public ActionResult PT()
        {
            ViewBag.gameTypeList = new List<PTGetCategory>(new PTGetCategory().GetGameCategory(SiteCoordinator.GetCurrenctCulture()));
            return View();
        }

        public ActionResult BS()
        {
            ViewBag.gameTypeList = new List<GameTypeItem>(new GameListPulling().GetDefaultGameTypeByProvider("BETSOFT", isMobileDevice()));
            return View();
        }

        public ActionResult AGS()
        {
            ViewBag.gameTypeList = new List<GameTypeItem>(new GameListPulling().GetDefaultGameTypeByProvider("AGS", isMobileDevice()));
            return View();
        }

        public ActionResult PNG()
        {
            ViewBag.gameTypeList = new List<GameTypeItem>(new GameListPulling().GetDefaultGameTypeByProvider("PNG", isMobileDevice()));

            return View();
        }

        public ActionResult GP3D()
        {
            ViewBag.gameTypeList = new List<GameTypeItem>(new GameListPulling().GetDefaultGameTypeByProvider("GP3D", isMobileDevice()));
            return View();
        }

        //public ActionResult IM()
        //{
        //    ViewBag.gameTypeList = new List<IMSlotGetCategory>(new IMSlotGetCategory().GetGameCategory(SiteCoordinator.GetCurrenctCulture()));
        //    return View();
        //}

        public ActionResult AG()
        {
            ViewBag.gameTypeList = new List<AGReference.GameTypeItem>(new AGReference.GameListPulling().GetDefaultGameType(isMobileDevice()));
            return View();
        }

        #endregion SLOT GAME PRODUCT MAIN VIEW

        public PartialViewResult GameCategory(string vendor, string provider, string gameType)
        {
            List<GameViewModel> uiGameViewModel = GetGameViewModels(vendor, provider, gameType);

            return PartialView("_GameSlot", uiGameViewModel);
        }

        #region HANDLE GP3D JACKPOT MODULE

        //GP3D JACKPOT HAVE DIFFERENT BEHAVIOUR WITH OTHER SLOT PROVIDER, THEREFORE SEPARATE OUT FROM COMMON METHOD TO GET GAME LIST
        public PartialViewResult GP3DJP(string vendor, string provider, string gameType)//, string P)
        {
            ViewBag.gameType = string.IsNullOrEmpty(gameType) ? "slo" : gameType;
            List<JackpotGroupList> returnList = new List<JackpotGroupList>(new JackpotPulling().GetJackpotGroup());

            returnList.Add(new JackpotGroupList
            {
                Code = "all",
                Name = gameType
            });

            ViewBag.jpTypeList = returnList;
            return PartialView();
        }

        public PartialViewResult GPJackPotGameCategory(string vendor, string provider, string gameType, string jpType, IConnectix.GameCenter.DataModels.Member msMember)
        {
            bool flagIsMobile = isMobileDevice();

            List<GameViewModel> uiGameViewModel = new List<GameViewModel>();
            List<GP3DJackpotViewModel> uiGP3DJackpotViewModel = new List<GP3DJackpotViewModel>();
            //BEFORE LOGIN, SHOW THE JACKPOT BY CULTURE, AFTER LOGIN SHOW THE JACKPOT BY MEMBER CURRENCY
            string jackpotCurrency;
            if (msMember == null)
                jackpotCurrency = GetDisplayCurrencyBeforeLogin();
            else
                jackpotCurrency = msMember.CurrencyCode;

            var jpList = new JackpotPulling().GetJackpotList(jpType, jackpotCurrency);
            var gmList = new GameListPulling().GetDefaultGameList(provider, gameType, isMobileDevice()).ToList();

            var CompileGameList = from a in gmList
                                  where a.JackpotGroupID == jpList.Select(x => x.GroupID).First()
                                  select a;

            foreach (var itemJP in jpList)
            {
                uiGP3DJackpotViewModel.Add(new GP3DJackpotViewModel()
                {
                    VendorCode = vendor,
                    GroupID = itemJP.GroupID,
                    GroupName = itemJP.GroupName,
                    SubGroupName = itemJP.SubGroupName,
                    Contribution = itemJP.Contribution,
                    Amount = itemJP.Amount
                });
            }

            foreach (var item in CompileGameList)
            {
                string gameCode = GetW88ItemGameCode(item, provider, flagIsMobile);
                uiGameViewModel.Add(new GameViewModel()
                {
                    VendorCode = vendor,
                    GameCode = gameCode,
                    //this part need revamp able handle multiple language
                    GameName = SiteCoordinator.GetCurrenctCulture().ToLower() == "en-us" ? item.GameName : string.IsNullOrEmpty(item.ChineseGameName) ? item.GameName : item.ChineseGameName,
                    GameType = gameType,
                    GameImagePath = GenerateGameImage(vendor, provider, gameType, gameCode),
                    GameUrl = GenerateSLOTGameUrl(vendor, provider, gameCode, item.GameName, ""),
                    JackpotValue = null
                });
            }

            ViewBag.uiGP3D = uiGP3DJackpotViewModel;
            return PartialView("_GameSlot", uiGameViewModel);
        }

        private string GetDisplayCurrencyBeforeLogin()
        {
            string x = SiteCoordinator.GetCurrenctCulture().ToLower();
            switch (x)
            {
                case "zh-cn": return "CNY";
                    break;

                default: return "CNY";
                    break;
            }
        }

        #endregion HANDLE GP3D JACKPOT MODULE

        #region HANDLE DIFFERENT PRODUCT TO GET GAME LIST

        private string GenerateSLOTGameUrl(string vendor, string provider, string gameCode, string gameName, string asgTypeCode)
        {
            bool flagIsMobile = isMobileDevice();

            if (vendor.ToUpper() == "W88")
            {
                string tmpUrl = string.Empty;
                if (provider.ToUpper() == "AGS")
                {
                    tmpUrl = AppSettings.Game_W88_URL + "?playMode=real&gameProvider=" + provider.ToUpper() + "&gameName=" + gameName + "&gameType=" + asgTypeCode + "&gameID=" + gameCode;
                }
                else
                {
                    tmpUrl = AppSettings.Game_W88_URL + "?playMode=real&gameProvider=" + provider.ToUpper() + "&gameID=" + gameCode;
                }

                if (flagIsMobile)
                    tmpUrl += "&mobileWeb=mweb";
                else
                    tmpUrl += "&mobileWeb=web";

                return tmpUrl;
                //switch (provider.ToUpper())
                //{
                //    case "BETSOFT":
                //        return AppSettings.Game_W88_URL + "?playMode=real&gameProvider=BETSOFT&gameID=" + gameCode;
                //        break;

                //    case "AGS":
                //        return AppSettings.Game_W88_URL + "?playMode=real&gameProvider=AGS&gameName=" + gameName + "&gameType=" + asgTypeCode + "&gameID=" + gameCode;
                //        break;

                //    case "CTXM":
                //        return AppSettings.Game_W88_URL + "?playMode=real&gameProvider=CTXM&gameID=" + gameCode;
                //        break;

                //    case "PNG":
                //        return AppSettings.Game_W88_URL + "?playMode=real&gameProvider=PNG&gameID=" + gameCode;
                //        break;

                //    case "GP3D":
                //        return AppSettings.Game_W88_URL + "?playMode=real&gameProvider=GP3D&gameID=" + gameCode;

                //    default:
                //        return "";
                //        break;
                //}
            }
            else if (vendor.ToUpper() == "PT")
            {
                return AppSettings.Game_PT_URL + "?GameCode=" + gameCode;
            }
            else if (vendor.ToUpper() == "IM")
            {
                return AppSettings.Game_IM_Slot_URL + "?GameCode=" + gameCode;
            }
            else if (vendor.ToUpper() == "AG")
            {
                return AppSettings.Game_AG_URL + "?type=" + gameCode + "&mobileWeb=web";
            }
            else
            {
                return string.Empty;
            }
        }

        private List<GameViewModel> GetGameViewModels(string vendor, string provider, string gameType)
        {
            bool flagIsMobile = isMobileDevice();

            List<GameViewModel> lt = new List<GameViewModel>();

            if (vendor.ToUpper() == "AG")
            {
                var GameList = new AGReference.GameListPulling().GetDefaultGameList(gameType, flagIsMobile);//.GetCustomGameList(gameType);

                foreach (var item in GameList)
                {
                    lt.Add(new GameViewModel()
                    {
                        VendorCode = vendor,
                        GameCode = item.Code.ToString(),
                        //this part need revamp able handle multiple language
                        GameName = SiteCoordinator.GetCurrenctCulture().ToLower() == "en-us" ? item.Name : string.IsNullOrEmpty(item.ChineseName) ? item.Name : item.ChineseName,
                        GameType = gameType,
                        GameImagePath = GenerateGameImage(vendor, provider, gameType, item.Code.ToString()),
                        GameUrl = GenerateSLOTGameUrl(vendor, provider, item.Code.ToString(), item.Name, ""),
                        JackpotValue = null
                    });
                }
            }
            else if (vendor.ToUpper() == "IM")
            {
                var GameList = new IMSlotGetGame().GetGame(gameType, SiteCoordinator.GetCurrenctCulture().ToLower());

                foreach (var item in GameList)
                {
                    lt.Add(new GameViewModel()
                    {
                        VendorCode = vendor,
                        GameCode = item.GameCode,
                        GameName = item.GameName,
                        GameType = gameType,
                        GameImagePath = GenerateGameImage(vendor, provider, gameType, item.GameCode),
                        GameUrl = GenerateSLOTGameUrl(vendor, provider, item.GameCode, item.GameName, ""),
                        JackpotValue = null
                    });
                }
            }
            else if (vendor.ToUpper() == "PT")
            {
                var GameList = new PTGetGame().GetGame(gameType, SiteCoordinator.GetCurrenctCulture().ToLower());

                foreach (var item in GameList)
                {
                    lt.Add(new GameViewModel()
                    {
                        VendorCode = vendor,
                        GameCode = item.GameCode,
                        GameName = item.GameName,
                        GameType = gameType,
                        GameImagePath = GenerateGameImage(vendor, provider, gameType, item.GameCode),
                        GameUrl = GenerateSLOTGameUrl(vendor, provider, item.GameCode, item.GameName, ""),
                        JackpotValue = string.IsNullOrEmpty(item.Jackpot) ? null : string.Format("{0:0,0.00}", Convert.ToDecimal(item.Jackpot))
                    });
                }
            }
            else if (vendor.ToUpper() == "W88")
            {
                var GameList = new GameListPulling().GetDefaultGameList(provider, gameType, flagIsMobile);

                foreach (var item in GameList)
                {
                    string gameName = SiteCoordinator.GetCurrenctCulture().ToLower() == "en-us" ? item.GameName : string.IsNullOrEmpty(item.ChineseGameName) ? item.GameName : item.ChineseGameName;
                    string gameCode = GetW88ItemGameCode(item, provider, flagIsMobile);
                    lt.Add(new GameViewModel()
                    {
                        VendorCode = vendor,
                        GameCode = gameCode,
                        //this part need revamp able handle multiple language
                        GameName = gameName,
                        GameType = gameType,
                        GameImagePath = GenerateGameImage(vendor, provider, gameType, gameCode),
                        GameUrl = GenerateSLOTGameUrl(vendor, provider, gameCode, item.GameName, item.AGSTypeCode),
                        JackpotValue = null
                    });
                }
            }
            return lt;
        }

        //ONLY BSG GOT DIFFERENT CODE FOR DIFFERENT MOBILE PLATFORM
        private string GetW88ItemGameCode(GameItem gameItem, string provider, bool isMobile)
        {
            if (provider.ToUpper() == "BETSOFT")
            {
                if (isMobile)
                {
                    MobileDevicePlatform key = GetMobileDevicePlatform();
                    if (key == MobileDevicePlatform.ANDRIOD)
                        return gameItem.AndriodCode;
                    else if (key == MobileDevicePlatform.IOS)
                        return gameItem.IOSCode;
                    else if (key == MobileDevicePlatform.WINDOW_PHONE)
                        return gameItem.WinPhoneCode;
                    else
                        return gameItem.AndriodCode;
                }
                else
                    return gameItem.GameCode;
            }
            else
            {
                return gameItem.GameCode;
            }
        }

        private string GetW88ItemGameName(GameItem gameItem, string provider)
        {
            if (provider.ToUpper() == "AGS")
            {
                return SiteCoordinator.GetCurrenctCulture().ToLower() == "en-us" ? gameItem.AGSDisplayName_EN : string.IsNullOrEmpty(gameItem.ChineseGameName) ? gameItem.AGSDisplayName_EN : gameItem.ChineseGameName;
            }
            else
            {
                return SiteCoordinator.GetCurrenctCulture().ToLower() == "en-us" ? gameItem.GameName : string.IsNullOrEmpty(gameItem.ChineseGameName) ? gameItem.GameName : gameItem.ChineseGameName;
            }
        }

        #endregion HANDLE DIFFERENT PRODUCT TO GET GAME LIST

        #region HANLDE IMAGE PATH > NEED TO REVAMP BECOME ONE

        //* NOT IM AND AG AND W88
        //private string GenerateGameImagePath(string vendor, string provider, string gameType, string gameCode)
        //{
        //    string ImageFullPath = string.Empty;
        //    string ImageFullPath2 = string.Empty;
        //    ImageFullPath = "/Image/SlotPageImage/GameIcon/" + vendor.ToUpper() + "/" + provider.ToUpper() + "/" + gameType + "/" + gameCode.Trim() + ".jpg";
        //    //NEED REVAMP THIS
        //    ImageFullPath2 = "/Image/SlotPageImage/GameIcon/" + vendor.ToUpper() + "/" + provider.ToUpper() + "/" + gameType + "/" + gameCode.Trim() + ".png";

        //    if (!System.IO.File.Exists(Server.MapPath(ImageFullPath)))
        //    {
        //        if (!System.IO.File.Exists(Server.MapPath(ImageFullPath2)))
        //            ImageFullPath = "/Image/SlotPageImage/lessimage.png";
        //        else
        //            return ImageFullPath2;
        //    }

        //    return ImageFullPath;
        //}

        //IM AND AG AND W88
        private string GenerateGameImage(string vendor, string provider, string gameType, string gameCode)
        {
            string ImageFullPath = "/Image/SlotPageImage/GameIcon/" + vendor.ToUpper() + "/" + provider.ToUpper() + "/" + gameCode.Trim() + ".jpg";

            string ImageFullPath2 = "/Image/SlotPageImage/GameIcon/" + vendor.ToUpper() + "/" + provider.ToUpper() + "/" + gameCode.Trim() + ".png";

            if (!System.IO.File.Exists(Server.MapPath(ImageFullPath)))
            {
                if (!System.IO.File.Exists(Server.MapPath(ImageFullPath2)))
                    ImageFullPath = "/Image/SlotPageImage/lessimage.png";
                else
                    return ImageFullPath2;
            }

            return ImageFullPath;
        }

        #endregion HANLDE IMAGE PATH > NEED TO REVAMP BECOME ONE

        //PT JACKPOT SLIDER
        public PartialViewResult JackpotSlider(string vendor, string provider, string gameType)
        {
            List<GameViewModel> uiGameViewModel = new List<GameViewModel>();

            var GameList =
                new PTGetGame().GetGame(string.IsNullOrEmpty(gameType) ? "" : gameType,
                    SiteCoordinator.GetCurrenctCulture().ToLower()).Where(x => x.Jackpot != null);

            foreach (var item in GameList)
            {
                uiGameViewModel.Add(new GameViewModel()
                {
                    GameCode = item.GameCode,
                    GameName = item.GameName,
                    GameType = item.GameType,
                    GameImagePath = GenerateGameImage(vendor, provider, item.GameType, item.GameCode),
                    GameUrl = GenerateSLOTGameUrl(vendor, provider, item.GameCode, item.GameName, ""),
                    JackpotValue = string.IsNullOrEmpty(item.Jackpot) ? null : string.Format("{0:0,0.00}", Convert.ToDecimal(item.Jackpot))
                });
            }
            return PartialView(uiGameViewModel);
        }

        #region MOBILE VIEW ALL PRODUCT GAME

        public ActionResult MGame()
        {
            //Sportbook
            ViewData["gameIBC"] = AppSettings.Game_IBC_URL + "?mobile=1";
            //ViewData["gameIMSPORT"] = AppSettings.Game_IMSPORT_URL + "?mobile=1";
            //ViewData["gameIMKeno"] = AppSettings.Game_IM_Keno_URL + "?mobile=1";
            //Casino

            ViewData["gameW88LiveDealer"] = "http://" + HttpContext.Request.Url.Host + AppSettings.apkAttachmentUrl;
            ViewData["gamePTLiveDealer"] = "http://mlive.jackpotmatrix.com";
            ViewData["gameAGLiveDealer"] = "http://agin.cc";

            //AG WEB = 0, AG MOBILE = 11
            ViewData["gameAGCasino"] = AppSettings.Game_AG_URL + "?type=" + (isMobileDevice() ? "11" : "0") + "&mobile=mweb";
            //SLOT
            ViewData["gamePTRNG"] = "http://mgames.jackpotmatrix.com";

            ViewData["liveChatUrl"] = AppSettings.LiveChatUrl;
            return View();
        }

        #endregion MOBILE VIEW ALL PRODUCT GAME

        private bool isMobileDevice()
        {
            return Request.Browser.IsMobileDevice ? true : false;
        }

        #region HANDLE MOBILE DEVICE PLATFORM, REVAMP IT

        private MobileDevicePlatform GetMobileDevicePlatform()
        {
            string strUserAgent = Request.UserAgent.ToString().Trim();

            if (strUserAgent.Contains("andriod"))
            {
                return MobileDevicePlatform.ANDRIOD;
            }
            else if (strUserAgent.Contains("iPhone") || strUserAgent.Contains("iPad"))
            {
                return MobileDevicePlatform.IOS;
            }
            else if (strUserAgent.Contains("Windows Phone"))
            {
                return MobileDevicePlatform.WINDOW_PHONE;
            }
            else
            {
                return MobileDevicePlatform.UNKNOWN;
            }
        }

        private enum MobileDevicePlatform
        {
            ANDRIOD,
            IOS,
            WINDOW_PHONE,
            UNKNOWN
        }

        #endregion HANDLE MOBILE DEVICE PLATFORM, REVAMP IT
    }
}