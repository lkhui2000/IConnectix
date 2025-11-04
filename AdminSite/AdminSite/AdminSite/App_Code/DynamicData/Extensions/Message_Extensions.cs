using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

public static class Message_Extensions
{

    public static void MessageAlert(this PageBase page, string message, string type, string callback = "")
    {
        (page as Page).MessageAlert(message, callback);
    }

   
    public static void MessageAlert(this Page page, string message, string callback = "")
    {
        var s = "document.iconnectix.Success.Show(\"{0}\",\"{1}\",{2});";
        var title = Resources.CommonMessageResource.Info;
        var m = String.Format(s, HttpUtility.HtmlEncode(message), title, String.IsNullOrEmpty(callback) ? "null" : callback);
        ScriptManager.RegisterStartupScript(page, page.GetType(), Guid.NewGuid().ToString(), m, true);

    }

    public static void MessageSuccess(this Page page, string message, string callback = "")
    {
        var s = "document.iconnectix.Success.Show(\"{0}\",\"{1}\",{2});";
        var title = Resources.CommonMessageResource.Success;
        var m = String.Format(s, HttpUtility.HtmlEncode(message), title, String.IsNullOrEmpty(callback) ? "null" : callback);
        ScriptManager.RegisterStartupScript(page, page.GetType(), Guid.NewGuid().ToString(), m, true);
    }


    public static void MessageFail(this Page page, string message, string callback = "")
    {
        var s = "document.iconnectix.Fail.Show(\"{0}\",\"{1}\",{2});";
        var title = Resources.CommonMessageResource.Fail;
        var m = String.Format(s, HttpUtility.HtmlEncode(message), title, String.IsNullOrEmpty(callback) ? "null" : callback);
        ScriptManager.RegisterStartupScript(page, page.GetType(), Guid.NewGuid().ToString(), m, true);
    }


    public static void MessageError(this Page page, string message, string callback = "")
    {
        var s = "document.iconnectix.Error.Show(\"{0}\",\"{1}\",{2});";
        var title = Resources.CommonMessageResource.UnknownError;
        var m = String.Format(s, HttpUtility.HtmlEncode(message), title, String.IsNullOrEmpty(callback) ? "null" : callback);
        ScriptManager.RegisterStartupScript(page, page.GetType(), Guid.NewGuid().ToString(), m, true);
    }


}