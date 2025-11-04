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


public partial class ReferChildrenField : NavigatableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{

    private const int MAX_DISPLAYLENGTH_IN_LIST = 25;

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
        //if (this.IsPostBack) return;
        //HyperLink1.Text = Resources.CommonControlKeywordResource.View + ChildrenColumn.ChildTable.DisplayName;
    }

    public override string FieldValueString
    {
        get
        {
            string value = base.FieldValueString;
            if (ContainerType == ContainerType.List && !this.UIHintParam_TextFull())
            {
                if (value != null && value.Length > MAX_DISPLAYLENGTH_IN_LIST)
                {
                    value = value.Substring(0, MAX_DISPLAYLENGTH_IN_LIST - 3) + "...";
                }
            }
            return value;
        }
    }

    protected string GetChildrenPath()
    {
        if (!this.AllowNavigation) return null;

        var childColumn = this.GetReferingChildrenColumn();
        var uri = childColumn.GetChildrenListPath(this.Row);
        var additionalQuery = this.UIHintParam_ReferChildrenAdditionalQueryString();
        if (string.IsNullOrEmpty(additionalQuery)) return uri;
        return uri + (uri.IndexOf("?") > 0 ? "&" : "?1=1&") + this.UIHintParam_ReferChildrenAdditionalQueryString();
    }

    private MetaChildrenColumn GetReferingChildrenColumn()
    {
        var referingColumnName = this.GetReferingChildrenColumnName();
        if (string.IsNullOrEmpty(referingColumnName)) return null;

        return this.Column.Table.GetColumn(referingColumnName) as MetaChildrenColumn;
    }

    private string GetReferingChildrenColumnName()
    {
        return this.UIHintParam_ReferChildrenChildrenColumnName();
    }



    public override Control DataControl
    {
        get
        {
            return HyperLink1;
        }
    }

}
