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



public partial class ForeignKeyMultipleWhereFilter : ObservableQueryableFilterUserControl //CustomQueryableFilterUserControl
{

    public readonly Regex SeparatorSpliter = new Regex(@"\s*,\s*");


    public readonly string Separator = ", ";


    public override Control FilterControl
    {
        get
        {
            return this.MultipleWhereText;
        }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            var value = this.DefaultMultipleValuesString;
            if (!String.IsNullOrEmpty(value))
            {
                this.MultipleWhereText.Text = value;
            }
        }

        this.MultipleWhereText.AutoPostBack = this.SubjectChangedAssigned();
    }


    public string[] DefaultMultipleValues
    {
        get
        {
            var values = DefaultMultipleValuesString;

            if (string.IsNullOrEmpty(values)) 
                return new string[] { };

            return SeparatorSpliter.Split(values);
        }
    }


    public string DefaultMultipleValuesString
    {
        get
        {
            var dic = DynamicDataRouteHandler.GetRequestContext(HttpContext.Current).RouteData.Values;

            if (this.ForeignKeyColumn == null) goto ReturnDefault;

            var names = Column.Name + "s";
            if (dic.ContainsKey(names))
            {
                return (dic[names] as string).Trim();
            }

        ReturnDefault:
            return this.DefaultValue??string.Empty;
        }
    }


    public string[] MultipleValues
    {
        get {
            if (!this.IsPostBack)
                return this.DefaultMultipleValues;

            if (string.IsNullOrEmpty(this.MultipleWhereText.Text.Trim()))
                return new string[] { };

            return SeparatorSpliter.Split(this.MultipleWhereText.Text.Trim()); 
        }
    }


    public string MultipleValuesString
    {
        get {
            return string.Join(Separator, this.MultipleValues);
        }
    }


    public override IQueryable GetQueryable(IQueryable source)
    {
        var filledValues = this.MultipleValues;

        if (filledValues.Count() == 0) return source;

        ParameterExpression parameterExpression = Expression.Parameter(source.ElementType, "item");

        //var property = this.UIHintParam_FilterForeignKeyPropertyName();
        var property = this.FilterHintParam_ForeignKeyMultipleWherePropertyName();
        

        Expression body = BuildQueryBody(parameterExpression, filledValues, property);
        if (body == null) return source;

        LambdaExpression lambda = Expression.Lambda(body, parameterExpression);
        MethodCallExpression whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { source.ElementType }, source.Expression, Expression.Quote(lambda));
        return source.Provider.CreateQuery(whereCall);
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


    private Expression BuildQueryBody(ParameterExpression parameterExpression, string[] filledValues, string property)
    {
        var columnPropertString = string.Format("{0}.{1}", this.Column.Name, property);

        Expression propertyExpression = LinqExpressionHelper.GetValue(LinqExpressionHelper.CreatePropertyExpression(parameterExpression, columnPropertString));

        BinaryExpression pre = null;
        foreach (var value in filledValues)
        {
            var pre2 = BuildEqualCompareExpression(propertyExpression, value, property);
            if (pre2 != null)
                pre = (pre == null ? pre2 : Expression.Or(pre, pre2));
        }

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
            return this.GetMultipleValuesEntities();
        }
        set
        {
            var values = value as IEnumerable;
            if (values == null) return;

            var referencePropertyName = this.FilterHintParam_ForeignKeyMultipleWherePropertyName();
            var property = this.ForeignKeyColumn.ParentTable.EntityType.GetProperty(referencePropertyName);

            var f1 = new Func<object, string>(o => { return property.GetValue(o).ToString(); });
            var f2 = new Func<object, string>(o => { return this.ForeignKeyColumn.ParentTable.GetPrimaryKeyString(o); });
            var f = (property == null) ? f2 : f1;

            var list = new List<string>();

            foreach (var v in values) {
                list.Add(f(v));
            }

            this.MultipleWhereText.Text = string.Join(Separator, list.ToArray());
            this.NotifySubjectChanged(value);
        }
    }


    public MetaForeignKeyColumn ForeignKeyColumn
    {
        get
        {
            return (MetaForeignKeyColumn)base.Column;
        }
    }


    protected object GetMultipleValuesEntities()
    {
        var values = this.MultipleValues;

        if (values == null || values.Count() == 0) return null;

        var referencePropertyName = this.FilterHintParam_ForeignKeyMultipleWherePropertyName();

        var results = this.GetForeignKeyReferencePropertyObjects(this.ForeignKeyColumn, referencePropertyName, values);
        
        var type2 = this.FilterHintParam_ForeignKeyPopulationFilterType();
        var name2 = this.FilterHintParam_ForeignKeyPopulationFilterFunctionName();

        if (type2 != null && name2 != null) {
            var defaultValues = this.GetForeignKeyReferencePropertyObjects(this.ForeignKeyColumn, referencePropertyName, this.DefaultMultipleValues);
            results = type2.GetMethod(name2).Invoke(null, new object[] { results, defaultValues, this.ObserveSubjects }) as IQueryable<object>;
        }

        return (results == null) ? null : results.ToList();
    }


    protected void MultipleWhereText_TextChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }
}
