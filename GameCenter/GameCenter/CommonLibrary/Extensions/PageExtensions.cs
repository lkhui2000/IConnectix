using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;

namespace IConnectix.CommonLibrary.Extensions
{
    public static class PageExtensions
    {
        public static string GetRequesterIP(this HttpContext ctx)
        {
            string result = String.Empty;
            result = ctx.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (null == result || result == String.Empty)
            {
                result = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            if (null == result || result == String.Empty)
            {
                result = HttpContext.Current.Request.UserHostAddress;
            }
            if (null == result || result == String.Empty)
            {
                return "0.0.0.0";
            }
            return result;
        }

        public static string GetRequesterIP(this Page u)
        {
            string result = String.Empty;
            result = HttpContext.Current.Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (null == result || result == String.Empty)
            {
                result = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            }
            if (null == result || result == String.Empty)
            {
                result = HttpContext.Current.Request.UserHostAddress;
            }
            if (null == result || result == String.Empty)
            {
                return "0.0.0.0";
            }
            return result;
        }

        public static string GetHostName(this Page p)
        {
            var hostName = (p.Request.ServerVariables["HTTP_HOST"] ?? p.Request.Url.Authority).ToLower();
            return hostName == "::1" ? "127.0.0.1" : hostName;
        }

        public static string GetHostName(this HttpContext c)
        {
            var hostName = (c.Request.ServerVariables["HTTP_HOST"] ?? c.Request.Url.Authority).ToLower();
            return hostName == "::1" ? "127.0.0.1" : hostName;
        }


        public static string GetUILanguage(this Page p)
        {
            return Thread.CurrentThread.CurrentUICulture.Name;
        }

        public static string GetUILanguage(this HttpContext p)
        {
            return Thread.CurrentThread.CurrentUICulture.Name;
        }


    }
}