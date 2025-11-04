using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;

using IConnectix.CommonLibrary.DataAnnotations;
using IConnectix.CommonLibrary.DynamicData;

public partial class ReferenceKeyFilter : CustomQueryableFilterUserControl //System.Web.DynamicData.QueryableFilterUserControl
{

    private static string NullValueString = Resources.CommonControlKeywordResource.DropdownNull;

    /*
    private new MetaForeignKeyColumn Column {
        get {
            return (MetaForeignKeyColumn)base.Column;
        }
    }*/

    public override Control FilterControl
    {
        get
        {
            return DropDownList1;
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (!Column.IsRequired)
            {
                if (!this.UIHintParam_HideNotSet())
                    DropDownList1.Items.Add(new ListItem(Resources.CommonControlKeywordResource.DropdownNotSet, NullValueString));
            }
            //PopulateListControl(DropDownList1);
            this.PopulateListControlForKeyValue(DropDownList1);

            // Set the initial value if there is one
            string initialValue = DefaultValue;
            if (!String.IsNullOrEmpty(initialValue))
            {
                DropDownList1.SelectedValue = initialValue;
            }
        }
    }




    public override IQueryable GetQueryable(IQueryable source)
    {
        string selectedValue = DropDownList1.SelectedValue;

        if (String.IsNullOrEmpty(selectedValue))
        {
            return source;
        }
        object value = Convert.ChangeType(selectedValue, this.Column.ColumnType);

        if (DefaultValues != null)
        {
            DefaultValues[Column.Name] = value;
        }

        return ApplyEqualityFilter(source, Column.Name, value);
    }

    /*
    public override IQueryable GetQueryable(IQueryable source) 
    {
        string selectedValue = DropDownList1.SelectedValue;
        if (String.IsNullOrEmpty(selectedValue)) {
            return source;
        }

        if (selectedValue == NullValueString) {
            return ApplyEqualityFilter(source, Column.Name, null);
        }

        IDictionary dict = new Hashtable();
        Column.ExtractForeignKey(dict, selectedValue);

        foreach (DictionaryEntry entry in dict) 
        {
            string key = (string)entry.Key;
            if(DefaultValues != null) {
                DefaultValues[key] = entry.Value;
            }
            source = ApplyEqualityFilter(source, Column.GetFilterExpression(key), entry.Value);
        }
        return source;
    }
    */


    protected void PopulateListControlForKeyValue(ListControl lc)
    {
        var table = this.GetTable();
        //var column = this.GetColumn();
        var column = table.PrimaryKeyColumns.FirstOrDefault();

        foreach (var row in table.GetQuery())
        {
            string displayString = table.GetDisplayString(row);
            string primaryKeyString = table.GetPrimaryKeyString(row);
            lc.Items.Add(new ListItem(displayString, primaryKeyString.TrimEnd(new char[0])));

        }

    }

    public MetaTable GetTable()
    {
        var dic = this.GetUIHintParameters();
        var tableName = dic["Table"] as string;
        if (string.IsNullOrEmpty(tableName))
            return null;
        return this.Column.Table.Model.GetTable(tableName);
        //return ASP.global_asax.DefaultModel.GetTable(tableName);
    }

    public MetaColumn GetColumn()
    {
        var dic = this.GetUIHintParameters();
        var columnName = dic["Column"] as string;

        var table = this.GetTable();

        if (string.IsNullOrEmpty(columnName) || table == null)
            return null;
        return table.GetColumn(columnName);
    }

    //protected IDictionary<string, object> GetUIHintParameters()
    //{
    //    var hint = this.Column.Attributes.OfType<FilterUIHintAttribute>().FirstOrDefault();
    //    if (hint != null)
    //        return hint.ControlParameters;
    //    return null;
    //}

}
