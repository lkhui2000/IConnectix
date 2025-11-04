using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;


public partial class ChildrenField : NavigatableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{
    
    private string _navigateUrl;

    public string NavigateUrl
    {
        get
        {
            return _navigateUrl;
        }
        set
        {
            _navigateUrl = value;
        }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        HyperLink1.Text = Resources.CommonControlKeywordResource.View + ChildrenColumn.ChildTable.DisplayName;
        //HyperLink1.Text = "View " + ChildrenColumn.ChildTable.DisplayName;
    }

    protected override void OnDataBinding(EventArgs e)
    {
        base.OnDataBinding(e);
    }

    protected string GetChildrenPath()
    {


        if (!this.AllowNavigation)
        {
            return null;
        }

        if (String.IsNullOrEmpty(NavigateUrl))
        {
            return ChildrenPath;
        }
        else
        {
            return BuildChildrenPath(NavigateUrl);
        }
    }



    public override Control DataControl
    {
        get
        {
            return HyperLink1;
        }
    }

}
