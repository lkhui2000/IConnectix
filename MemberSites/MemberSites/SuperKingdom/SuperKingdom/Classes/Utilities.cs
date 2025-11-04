//using IConnectix.GameCenter.Loggging;
using IConnectix.CommonLibrary.Logging;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;

namespace SuperKingdom.Classes
{
    public class Utilities
    {
        private static ILogger logger = LogManager.Instance.Logger;

        #region PredefineData

        public static string GetCustomerServiceEmail()
        {
            return ConfigurationManager.AppSettings["CustomerServiceEmail"];
        }

        public static string GetQQServiceNumber()
        {
            return ConfigurationManager.AppSettings["QQServiceNumber"];
        }

        public static string Get_Games_IBC_URL()
        {
            return ConfigurationManager.AppSettings["Game_IBC_URL"];
        }

        public static string Get_Games_PT_URL()
        {
            return ConfigurationManager.AppSettings["Game_PT_URL"];
        }

        public static string Get_Games_AG_URL()
        {
            return ConfigurationManager.AppSettings["Game_AG_URL"];
        }

        public static string Get_Games_ASG_URL()
        {
            return ConfigurationManager.AppSettings["Game_ASG_URL"];
        }

        public static string Get_Games_W88_URL()
        {
            return ConfigurationManager.AppSettings["Game_W88_URL"];
        }

        public static string GetWeChatID()
        {
            return ConfigurationManager.AppSettings["WeChatID"];
        }

        public static string GetSkypeID()
        {
            return ConfigurationManager.AppSettings["SkypeID"];
        }

        public static string GetRewardServiceEmail()
        {
            return ConfigurationManager.AppSettings["RewardServiceEmail"];
        }

        public static string GetPaymentServiceEmail()
        {
            return ConfigurationManager.AppSettings["PaymentServiceEmail"];
        }

        public static string GetLiveChatUrl()
        {
            return ConfigurationManager.AppSettings["LiveChatUrl"];
        }

        public static List<SelectListItem> GetSecurityQuestion()
        {
            List<SelectListItem> myList = new List<SelectListItem>();
            var data = new[]{
                 new SelectListItem{ Value="1",Text= Resources.StaticDataResourceMapping.CommonStaticData.SecurityQ1},
                 new SelectListItem{ Value="2",Text= Resources.StaticDataResourceMapping.CommonStaticData.SecurityQ2},
             };

            myList = data.ToList();

            return myList;
        }

        public static List<SelectListItem> GetStatusType()
        {
            List<SelectListItem> myList = new List<SelectListItem>();
            var data = new[]{
                 new SelectListItem{ Value="Done",Text= "Done"},
                 new SelectListItem{ Value="Pending",Text= "Pending"},
             };

            myList = data.ToList();

            return myList;
        }

        #endregion PredefineData
    }
}