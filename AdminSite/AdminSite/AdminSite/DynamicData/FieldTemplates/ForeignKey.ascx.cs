using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using DynamicData;


public partial class ForeignKeyField : NavigatableFieldTemplateUserControl//System.Web.DynamicData.FieldTemplateUserControl
{


    public bool IsParentTableScaffold()
    {
        return this.ForeignKeyColumn.ParentTable.Scaffold;
    }

    public string NavigateUrl
    {
        get;
        set;
    }


    protected string GetDisplayString()
    {
        object value = FieldValue;

        if (value == null)
        {
            if (this.UIHintParam_ForeignKeyEditNotSetMeansAll())
                return Resources.CommonControlKeywordResource.DropdownAll;
            return FormatFieldValue(ForeignKeyColumn.GetForeignKeyString(Row));
        }
        else
        {
            return FormatFieldValue(ForeignKeyColumn.ParentTable.GetDisplayString(value));
        }
    }

    protected string GetNavigateUrl()
    {
        if (!AllowNavigation)
        {
            return null;
        }

        if (String.IsNullOrEmpty(NavigateUrl))
        {
            return ForeignKeyPath;
        }
        else
        {
            return BuildForeignKeyPath(NavigateUrl);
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
