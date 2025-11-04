
using IConnectix.Application.Identity;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Routing;
using System.Web.Security;
using System.Web.UI;

/// <summary>
/// Summary description for Page_ExtensionMethod
/// </summary>
public static class ExtensionMethods_Page
{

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

    public static string GetRequesterIP(this HttpContext u)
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

    public static bool IsLocalHost(this Page p)
    {
        var host = (p.GetHostName()??"").ToLower();
        var list = new List<string>() { "127.0.0.1", "localhost" };
        return list.Any(x=>host.IndexOf(x)>=0);
    }
    
    public static ApplicationUser GetCurrentUser(this Page page)
    {
        var manager = page.GetApplicationUserManager();
        var user = manager.FindById(page.User.Identity.GetUserId());
        return user;
    }

    public static ApplicationUser GetCurrentUser(this HttpContext context)
    {
        var manager = context.GetApplicationUserManager();
        var user = manager.FindById(context.User.Identity.GetUserId());
        return user;
    }

    public static bool IsCurrentUserInRoles(this Page page, params string[] roles)
    {
        var manager = page.GetApplicationUserManager();
        var userID = page.User.Identity.GetUserId();
        return roles.Any(z => manager.IsInRole(userID, z)) || page.GetCurrentUser().UserName == "Admin";
    }

    public static bool IsCurrentUserInRoles(this HttpContext context, params string[] roles)
    {
        var manager = context.GetApplicationUserManager();
        var userID = context.User.Identity.GetUserId();
        return roles.Any(z => manager.IsInRole(userID, z)) || context.GetCurrentUser().UserName == "Admin";
    }
}