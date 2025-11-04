using Autofac;
using Autofac.Integration.Web;
using IConnectix.GameCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

//using IConnectix.GameCenter.Loggging;
using IConnectix.GameCenter.Extensions;
using System.Web.Routing;

using IConnectix.CommonLibrary.Extensions;


public partial class _Default : System.Web.UI.Page
{
    public SiteManager SiteManager { get; set; }

    public PaymentManager PaymentManager { get; set; }
    //public ILogger Logger { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        //this.Label1.Text = this.SiteManager != null ? "not notnotno" : "yes......";
        this.Label1.Text  = this.SiteManager.GetSiteName();
        this.Label1.Text = this.SiteManager.GetCurrentSiteDomain();

        var banks = this.SiteManager.GetBanks("CNY");

        //banks.First().GetCultureName()
        this.DropDownList1.DataSource = banks;
        this.DropDownList1.DataTextField = "Name";
        this.DropDownList1.DataValueField = "Code";
        this.DropDownList1.DataBind();

        this.Label1.Text = this.PaymentManager.SiteCoordinator != null ? "Not Null ": "Is Null ler"; 
        //this.Label1.Text = this.Page.GetHostName();

        //var c = (IContainerProviderAccessor)HttpContext.Current.ApplicationInstance;
        //var aaa = c.ContainerProvider.ApplicationContainer.ResolveNamed<IAAA>("BBB");
        //this.Label1.Text = aaa.GetHello();

        //IConnectix.GameCenter.Loggging.LoggerManager.Logger = this.Logger;
        
        //"WHHHHHHHHHHHHHHH".TraceMe("Test trace me");

        //this.Label1.Text = this.Page.GetRouteUrl("Hello", new { AAA = "Wtttttttt" });
        //RouteTable.Routes["Hello"].GetVirtualPath(HttpContext.)

        //NLog.LogManager.GetCurrentClassLogger().Error("WHHHHHHHHHHHHHHHHHHHHHHHHHHHHH");

        //this.Label1.Text = IConnectix.GameCenter.PaymentGateway.RouteHandlers.FundInBackResponseRouteHandler.GetFullURL("www.apple.com", false, new { UID = Guid.NewGuid() });

        
        //this.Label1.Text = (EqualityComparer<object>.Default.Equals(0, default(string))).ToString();
    }
}