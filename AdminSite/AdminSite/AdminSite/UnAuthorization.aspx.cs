using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System;
using System.Web;
using System.Web.UI;
using AdminSite;
using IConnectix.Application.Identity;

public partial class UnAuthorization : PageBase
{
    private string SignInURI = SiteURL.LoginURL;
    protected override void OnInit(EventArgs e)
    {
        var qs = HttpUtility.ParseQueryString(HttpContext.Current.Request.Url.Query);
        SignInURI = SignInURI + "?" + qs.ToString();

        

        if (!HttpContext.Current.User.Identity.IsAuthenticated) {
            this.Response.Redirect(SignInURI);
        }
            
        base.OnInit(e);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        this.lnkSignIn.NavigateUrl = SignInURI;
    }

}