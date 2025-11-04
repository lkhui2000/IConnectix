using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;
using DynamicData.RouteHandlers;
using System.Web.Routing;
using System.ComponentModel;


public partial class ReferRecordField : NavigatableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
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

        var modelName = this.UIHintParam_ReferRecordModelName();
        var tableName = this.UIHintParam_ReferRecordTableName();
        var columnName = this.UIHintParam_ReferRecordColumnName();
        var actionName = this.UIHintParam_ReferRecordPageAction();

        if (String.IsNullOrEmpty(tableName))
        {
            var ftype = this.UIHintParam_ReferRecordGetTableNameType();
            var fname = this.UIHintParam_ReferRecordGetTableNameFunctionName();
            if (ftype != null && !string.IsNullOrEmpty(fname)) {
                tableName = ftype.GetMethod(fname).Invoke(null, new object[] { (this.Row as ICustomTypeDescriptor).GetPropertyOwner(null) }) as string;
            }
        } 

       

        var model = string.IsNullOrEmpty(modelName) ? MetaModelsRouteHandler.GetModel(Context) : Global.MetaModels[modelName];
        MetaTable table = null;
        if(!string.IsNullOrEmpty(tableName) && !model.TryGetTable(tableName, out table))
            table = this.Table;

        

        //var column = string.IsNullOrEmpty(columnName) ? this.Column : table.GetColumn(columnName);
        //var converter = TypeDescriptor.GetConverter(property.Type);

        RouteValueDictionary rdic;
        var value = this.FieldValue;
        if (string.IsNullOrEmpty(columnName))
        {
            if (table.PrimaryKeyColumns.Count > 1)
                rdic = this.GetRouteDictionary(table, value as string);
            else
                rdic = this.GetRouteDictionary(table.PrimaryKeyColumns.First(), value);
        }
        else {
            rdic = this.GetRouteDictionary(table.GetColumn(columnName), value);
        }

        //var uri = table.GetActionPath(actionName ?? PageAction.Details, new RouteValueDictionary() { { column.Name, this.FieldValue } });
        var uri = table.GetActionPath(actionName ?? PageAction.Details, rdic);
        return uri;



        //Global.MetaModels[]
        //var childColumn = this.GetReferingChildrenColumn();
        //var uri = childColumn.GetChildrenListPath(this.Row);
        //var additionalQuery = this.UIHintParam_ReferChildrenAdditionalQueryString();
        //if (string.IsNullOrEmpty(additionalQuery)) return uri;
        //return uri + (uri.IndexOf("?") > 0 ? "&" : "?1=1&") + this.UIHintParam_ReferChildrenAdditionalQueryString();
    }

    private RouteValueDictionary GetRouteDictionary(MetaTable table, string values)
    {
        RouteValueDictionary rdic = new RouteValueDictionary();
        if (string.IsNullOrEmpty(values)) return rdic;

        var values2 = values.Split(',');
        var dic = table.PrimaryKeyColumns;
        dic.Zip(values2, (x, v) => { return new Tuple<string, string>(x.Name, v); }).ToList().ForEach(x =>
        {
            rdic.Add(x.Item1, x.Item2);
        });
        return rdic;
    }

    private RouteValueDictionary GetRouteDictionary(MetaColumn column, object value)
    {
        return new RouteValueDictionary() { { column.Name, value } };
    }

    //private MetaChildrenColumn GetReferingChildrenColumn()
    //{
    //    var referingColumnName = this.GetReferingChildrenColumnName();
    //    if (string.IsNullOrEmpty(referingColumnName)) return null;

    //    return this.Column.Table.GetColumn(referingColumnName) as MetaChildrenColumn;
    //}

    //private string GetReferingChildrenColumnName()
    //{
    //    return this.UIHintParam_ReferChildrenChildrenColumnName();
    //}



    public override Control DataControl
    {
        get
        {
            return HyperLink1;
        }
    }

}
