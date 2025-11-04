using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.DynamicData;

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.Extensions;
using System.Web.Routing;
using DynamicData;

public partial class DynamicData_FieldTemplates_ReferenceKey : NavigatableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl 
{
    


    public override Control DataControl
    {
        get
        {
            return this.Literal1;
        }
    }


    public bool IsParentTableScaffold()
    {
        var table = this.GetTable();
        return table == null ? false : table.Scaffold;
    }

    public string NavigateUrl
    {
        get;
        set;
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


    protected string GetDisplayString()
    {

        object value = this.GetForeignKeyObject();

        if (value == null)
        {
            return this.FieldValueString;
        }
        else
        {
            var table = this.GetTable();
            return FormatFieldValue(table.GetDisplayString(value)) ;
        }

        /*
        object value = FieldValue;

        if (value == null)
        {
            return FormatFieldValue(ForeignKeyColumn.GetForeignKeyString(Row));
        }
        else
        {
            return FormatFieldValue(ForeignKeyColumn.ParentTable.GetDisplayString(value));
        }*/
    }

    
     

    protected object GetForeignKeyObject()
    {
        var keyValue = this.FieldValue;
        var dic = this.GetUIHintParameters();
        var table = this.GetTable();
        var column = table.PrimaryKeyColumns.FirstOrDefault();
        //var column = this.GetColumn();
        if (table == null || column == null) return keyValue;

        var f = new Func<object>(() =>
        {
            var query = table.GetQuery();

            // row
            var entityParam = Expression.Parameter(column.Table.EntityType, "row");

            //row.ID
            var property = Expression.Property(entityParam, column.EntityTypeProperty);

            // constant
            var constant = Expression.Constant(keyValue, property.Type);

            //row.ID == constant 
            var equal = Expression.Equal(property, constant);

            var whereLambda = Expression.Lambda(equal, entityParam);

            var whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { query.ElementType }, query.Expression, whereLambda);

            //var firstOrDefault = Expression.Call(typeof(Queryable), "FirstOrDefault", new Type[] { query.ElementType }, whereCall);
            //var result = query.Provider.CreateQuery(firstOrDefault);
            //return result;

            var result = query.Provider.CreateQuery(whereCall);
            var e = result.GetEnumerator();
            return e.MoveNext() ? e.Current : null;
        });
        var key = string.Format("{0}{1}{2}", table.Name, column.Name, keyValue);
        return f.GetCache(key, TimeSpan.FromMinutes(30));

    }


    

    protected string GetNavigateUrl()
    {
        if (!this.AllowNavigation)
        {
            return null;
        }

        return BuildForeignKeyPath(NavigateUrl);
    }

    protected new string BuildForeignKeyPath(string path)
    {
        var table = this.GetTable();
        var column = table.PrimaryKeyColumns.FirstOrDefault();

        return table.GetActionPath(PageAction.Details, new RouteValueDictionary() { { column.Name, this.FieldValue } });
    }


}