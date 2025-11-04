using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using IConnectix.CommonLibrary.Composition;
using System.Linq;
using System.Linq.Expressions;
using System.Web.UI;

/// <summary>
/// Summary description for SiteURL
/// </summary>
public class SiteURL
{
    private static SiteURL _instance = new SiteURL();
    private static SiteURL Instance
    {
        get
        {
            //if (_instance == null)
            //{
            //    _instance = new SiteURL();
            //    lock (Global.MEFCompositionContainer)
            //        Global.MEFCompositionContainer.ComposeParts(_instance);
            //    CompositionContainerContext.ContainerAccessProvider.MEFContainer.ComposeParts(_instance);
            //}
            return _instance;
        }
    }
    private SiteURL() { }



    #region Static Properties



    //[Export("HomeURL", typeof(string))]
    public static string HomeURL
    {
        get
        {
            return "/Default.aspx";
            //HttpContext.Current.GetOwinContext()
            //return GetSpecificOrDefault(Instance.HomeURLs, "/Default.aspx");
        }
    }


    //[Export("LoginURL", typeof(string))]
    public static string LoginURL
    {
        get
        {
            return "/Account/Login.aspx";
            //return GetSpecificOrDefault(Instance.LoginURLs, "/Account/Login.aspx");
        }
    }


    //[Export("UserAccountURL", typeof(string))]
    public static string UserAccountURL
    {
        get
        {
            return "/Account/MyAccount.aspx";
            //return GetSpecificOrDefault(Instance.UserAccountURLs, "/Account/MyAccount.aspx?aaa");
        }
    }


    //[Export("UserChangePasswordURL", typeof(string))]
    public static string UserChangePasswordURL
    {
        get
        {
            return "/Account/ChangePassword.aspx";
            //return GetSpecificOrDefault(Instance.UserChangePasswordURLs, "/Account/ChangePassword.aspx");
        }
    }

    #endregion

    //private static string GetSpecificOrDefault(IEnumerable<Lazy<string, IDictionary<string, object>>> list, string defaultValue = null, Func<Lazy<string, IDictionary<string, object>>, bool> expression = null)
    //{
    //    if (list == null || list.Count() == 0) return defaultValue;

    //    if (expression == null)
    //    {
    //        return list.GetLatest(x => Version.Parse(x.Metadata["Version"] as string));
    //    }

    //    return list.Where(expression).FirstOrDefault().Value;
    //}


}

