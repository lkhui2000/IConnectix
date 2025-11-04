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

public partial class EnumerationMultipleWhereFilter : CustomQueryableFilterUserControl
{

    public readonly Regex Separator = new Regex(@"\s*,\s*");

    public MetaChildrenColumn ChildrenColumn
    {
        get {
            return this.Column as MetaChildrenColumn;
        }
    }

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

    public string[] MultipleDefaultValues
    {
        get
        {
            var values = MultipleDefaultValuesString;

            if (string.IsNullOrEmpty(values)) return new string[] { };

            return Separator.Split(values);
        }
    }

    public string MultipleDefaultValuesString
    {
        get
        {
            var dic = DynamicDataRouteHandler.GetRequestContext(HttpContext.Current).RouteData.Values;

            if (this.ChildrenColumn == null) goto ReturnDefault;


            var names = ChildrenColumn.Name + "s";
            if (dic.ContainsKey(names))
            {
                return (dic[names] as string).Trim();
            }

        ReturnDefault:
            return string.Empty;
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

        var property = this.UIHintParam_FilterChildrenPropertyName();
        

        Expression body = BuildQueryBody(parameterExpression, filledValues, property);
        if (body == null) return source;

        LambdaExpression lambda = Expression.Lambda(body, parameterExpression);
        MethodCallExpression whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { source.ElementType }, source.Expression, Expression.Quote(lambda));
        return source.Provider.CreateQuery(whereCall);
    }


    private Expression BuildQueryBody(ParameterExpression parameterExpression, string[] filledValues, string property)
    {
        var childColumn = this.ChildrenColumn.ChildTable.Columns.FirstOrDefault(x=>x.Name == property);

        var columnPropertString = this.ChildrenColumn.Name;
        Expression propertyExpression = LinqExpressionHelper.GetValue(LinqExpressionHelper.CreatePropertyExpression(parameterExpression, columnPropertString));

        //var array = BuildNewArrayExpression(childColumn.ColumnType, filledValues);

        BinaryExpression pre = null;

        //foreach (var value in filledValues)
        //{
        //    var pre2 = BuildEqualCompareExpression(propertyExpression, value, property);
        //    if (pre2 != null)
        //        pre = (pre == null ? pre2 : Expression.Or(pre, pre2));
        //}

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




    private void BuildAnyBinaryExpression(ParameterExpression parameterExpression, Expression propertyExpression, NewArrayExpression arrayExpression)
    {
        //Expression.Call(typeof(Queryable), "Any", new Type[]{}, 
        //Expression.Lambda()
        /*
        ParameterExpression employeesParameter = Expression.Parameter(typeof(Employee), "e");
        MemberExpression subordinatesProperty = Expression.Property(employeesParameter, typeof(Employee).GetProperty("Subordinates"));

        MethodCallExpression hasSubordinates = Expression.Call(typeof(Enumerable),
            "Any",
            new Type[] { typeof(Employee) },
            subordinatesProperty);

        LambdaExpression whereLambda = Expression.Lambda(hasSubordinates, employeesParameter);
        MethodCallExpression whereExpression = Expression.Call(typeof(Queryable),
            "Where",
            new Type[] { typeof(Employee) },
            Expression.Constant(dataContext.Employees),
            whereLambda); 
        */
    }

    private NewArrayExpression BuildNewArrayExpression(Type type, string[] filledValues)
    {
        var list = new List<Expression>();
        filledValues.ToList().ForEach(x=>
        {
            var c = BuildConstantExpression(type, x);
            if(c!=null)
                list.Add(c);
        });
        return Expression.NewArrayInit(type, list);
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


}
