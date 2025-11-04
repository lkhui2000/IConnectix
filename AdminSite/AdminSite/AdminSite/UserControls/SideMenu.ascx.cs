using SiteMapProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Controls_SideMenu : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (this.IsPostBack) return;

        //var p = SiteMap.Providers["CustomXmlSiteMapProvider"] as CustomXmlSiteMapProvider; ;
        //this.Menu1.DataSource = p.GetRootNode().GetHierarchicalDataSourceView();
        //this.Menu1.DataBind();

        //SiteMapProvider = (SiteMapProvider == "CustomXmlSiteMapProvider1" ? "CustomXmlSiteMapProvider2" : "CustomXmlSiteMapProvider1");
        //this.SiteMapDataSource1.SiteMapProvider = SiteMapProvider;
        
    }

    public string SiteMapProvider
    {
        get {
            return this.Session["MenuSiteMapProvider"] as string;
        }
        set {
            this.Session["MenuSiteMapProvider"] = value;
        }
    }

    //public class MyMenu : Menu
    //{
    //    public override void RenderBeginTag(HtmlTextWriter writer)
    //    {
    //        //base.RenderBeginTag(writer);
    //    }

    //    protected override void Render(HtmlTextWriter writer)
    //    {
    //        foreach (MenuItem item in this.Items)
    //        { 
                
    //        }
    //        base.Render(writer);
    //    }

    //    public override void RenderEndTag(HtmlTextWriter writer)
    //    {
    //        //base.RenderEndTag(writer);
    //    }
    //}
}