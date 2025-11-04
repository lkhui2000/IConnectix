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

public partial class MultipleWhereFilter : CustomQueryableFilterUserControl//System.Web.DynamicData.QueryableFilterUserControl
{

    private static string NullValueString = "";

    public override Control FilterControl
    {
        get
        {
            return this.MultipleWhereText;
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {

            var value = this.MultipleDefaultValuesString;
            if (!String.IsNullOrEmpty(value))
            {
                this.MultipleWhereText.Text = value;
            }

        }
    }


    

    public readonly Regex Separator = new Regex(@"\s*,\s*");

    public string[] MultipleDefaultValues
    {
        get {
            var values = MultipleDefaultValuesString;

            if (string.IsNullOrEmpty(values)) return new string[] { };

            return Separator.Split(values);
        }
    }

    public string MultipleDefaultValuesString
    {
        get {
            var dic = DynamicDataRouteHandler.GetRequestContext(HttpContext.Current).RouteData.Values;
            

            if (Column == null) goto ReturnDefault;


            var names = Column.Name + "s";
            if (dic.ContainsKey(names))
            {
                return (dic[names] as string).Trim();
            }

        ReturnDefault:
            return this.DefaultValue ?? string.Empty;
        }
    }


    private string[] GetFilledMultipleValues()
    {
        if (string.IsNullOrEmpty(this.MultipleWhereText.Text.Trim()))
            return new string[] { };

        return Separator.Split(this.MultipleWhereText.Text.Trim());
    }


    private static Expression CreatePropertyExpression(Expression parameterExpression, string propertyName)
    {
        Expression expression = null;
        foreach (string str in propertyName.Split(new char[] { '.' }))
        {
            if (expression == null)
            {
                expression = Expression.PropertyOrField(parameterExpression, str);
            }
            else
            {
                expression = Expression.PropertyOrField(expression, str);
            }
        }
        return expression;
    }



    public override IQueryable GetQueryable(IQueryable source)
    {
        var filledValues = this.GetFilledMultipleValues();
        if (filledValues.Count() == 0) return source;

        ParameterExpression parameterExpression = Expression.Parameter(source.ElementType, "item");

        Expression body = BuildQueryBody(parameterExpression, filledValues);
        if (body == null) return source;

        LambdaExpression lambda = Expression.Lambda(body, parameterExpression);
        MethodCallExpression whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { source.ElementType }, source.Expression, Expression.Quote(lambda));
        return source.Provider.CreateQuery(whereCall);
    }


    private Expression BuildQueryBody(ParameterExpression parameterExpression, string[] filledValues)
    {
        var column = this.Column;

        Expression propertyExpression = LinqExpressionHelper.GetValue(LinqExpressionHelper.CreatePropertyExpression(parameterExpression, column.Name));

        BinaryExpression pre = null;
        foreach (var value in filledValues)
        {
            var pre2 = BuildEqualCompareExpression(propertyExpression, value);
            if (pre2 != null)
                pre = (pre == null ? pre2 : Expression.Or(pre, pre2));
        }

        return pre;

    }

    private BinaryExpression BuildCompareExpression(Expression propertyExpression, object value, Func<Expression, Expression, BinaryExpression> comparisonFunction)
    {
        ConstantExpression valueExpression = Expression.Constant(value);
        BinaryExpression comparison = comparisonFunction(propertyExpression, valueExpression);
        return comparison;
    }

    private BinaryExpression BuildEqualCompareExpression(Expression propertyExpression, object value)
    {
        try
        {
            TypeConverter c = TypeDescriptor.GetConverter(Column.ColumnType);
            ConstantExpression valueExpression = Expression.Constant(c.ConvertTo(value, Column.ColumnType));
            BinaryExpression comparison = Expression.Equal(propertyExpression, valueExpression);
            return comparison;            
        }
        catch { 
            return null;
        }
    }


}
