using NotAClue.Web.DynamicData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.DataAnnotations;
using System.Text.RegularExpressions;
using DynamicData;



public partial class ForeignKeyTextFilter : ObservableQueryableFilterUserControl //CustomQueryableFilterUserControl
{

    public override Control FilterControl
    {
        get
        {
            return this.ForeignKeyText;
        }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            var value = DefaultValue;
            if (!String.IsNullOrEmpty(value))
            {
                this.ForeignKeyText.Text = value;
            }
        }

        this.ForeignKeyText.AutoPostBack = this.SubjectChangedAssigned();
    }



    public new string DefaultValue
    {
        get {
            var o = this.GetForeignKeyObject(this.ForeignKeyColumn, base.DefaultValue);
            return this.GetPropertystring(o);
        }
    }


    public override IQueryable GetQueryable(IQueryable source)
    {
        var textValue = this.ForeignKeyText.Text;
        return this.GetQueryable(source, textValue);
    }

    private IQueryable GetQueryable(IQueryable source, string textValue)
    {
        if (string.IsNullOrEmpty(textValue)) return source;

        ParameterExpression parameterExpression = Expression.Parameter(source.ElementType, "item");

        var property = this.FilterHintParam_ForeignKeyTextPropertyName();


        Expression body = BuildQueryBody(parameterExpression, textValue, property);
        if (body == null) return source;

        LambdaExpression lambda = Expression.Lambda(body, parameterExpression);
        MethodCallExpression whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { source.ElementType }, source.Expression, Expression.Quote(lambda));
        return source.Provider.CreateQuery(whereCall);
 
    }


    //private static Expression CreatePropertyExpression(Expression parameterExpression, string propertyName)
    //{
    //    Expression expression = null;
    //    foreach (string str in propertyName.Split(new char[] { '.' }))
    //    {
    //        if (expression == null)
    //        {
    //            expression = Expression.PropertyOrField(parameterExpression, str);
    //        }
    //        else
    //        {
    //            expression = Expression.PropertyOrField(expression, str);
    //        }
    //    }
    //    return expression;
    //}


    private Expression BuildQueryBody(ParameterExpression parameterExpression, string value, string property)
    {
        var columnPropertString = string.Format("{0}.{1}", this.Column.Name, property);

        Expression propertyExpression = LinqExpressionHelper.GetValue(LinqExpressionHelper.CreatePropertyExpression(parameterExpression, columnPropertString));

        BinaryExpression pre = BuildEqualCompareExpression(propertyExpression, value, property); ;

        return pre;
    }


    private BinaryExpression BuildEqualCompareExpression(Expression propertyExpression, object value, string property)
    {
        var column = this.Column as MetaForeignKeyColumn;
        var type = column.ParentTable.Columns.FirstOrDefault(x => x.Name == property).ColumnType;
        var valueExpression = BuildConstantExpression(type, value);
        if (valueExpression == null) return null;
        var binaryExpression = Expression.Equal(propertyExpression, valueExpression);
        return binaryExpression;
    }


    private ConstantExpression BuildConstantExpression(Type type, object value)
    {
        try
        {
            TypeConverter c = TypeDescriptor.GetConverter(type);
            return Expression.Constant(c.ConvertTo(value, type));
        }
        catch {
            return null;
        }
    }


    public override object SubjectValue
    {
        get
        {
            var table = this.ForeignKeyColumn.Table;
            var source = this.GetQueryable(table.GetQuery());
            return source.GetEnumerator().Current;
        }
        set
        {
            var s = GetPropertystring(value);
            this.ForeignKeyText.Text = s;
            this.NotifySubjectChanged(value);
        }
    }

    private string GetPropertystring(object o)
    {
        var property = this.FilterHintParam_ForeignKeyTextPropertyName();
        if (o == null) return "";
        return o.GetType().GetProperty(property).GetGetMethod().Invoke(o, null) as string;
    }


    public MetaForeignKeyColumn ForeignKeyColumn
    {
        get
        {
            return (MetaForeignKeyColumn)base.Column;
        }
    }



    protected void ForeignKeyText_TextChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }
}
