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
using DynamicData;
using System.Text.RegularExpressions;

public partial class ForeignKeyMultipleSelectFilter : ObservableQueryableFilterUserControl //CustomQueryableFilterUserControl
{

    public readonly string Separator = ", ";


    public readonly Regex SeparatorSpliter = new Regex(@"\s*,\s*");


    private static string NullValueString = Resources.CommonControlKeywordResource.DropdownNull;


    private static void AssignControlSelectedValues(ListControl control, string[] values)
    {
        foreach (ListItem item in control.Items)
        {
            item.Selected = values.Any(x => x == item.Value);
        }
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

            var names = ForeignKeyColumn.Name + "s";
            if (dic.ContainsKey(names))
            {
                return (dic[names] as string).Trim();
            }

        ReturnDefault:
            return string.Empty;
        }
    }


    public string[] MultipleValues
    {
        get
        {
            if (!this.IsPostBack)
                return this.DefaultMultipleValues;

            return this.ListBox1.Items.Cast<ListItem>()
                .Where(x => x.Selected)
                .Select(x => x.Value)
                .ToArray();
        }
    }


    public string MultipleValuesString
    {
        get
        {
            return string.Join(Separator, this.MultipleValues);
        }
    }


    public MetaForeignKeyColumn ForeignKeyColumn
    {
        get
        {
            return (MetaForeignKeyColumn)base.Column;
        }
    }


    public override Control FilterControl
    {
        get
        {
            return this.ListBox1;
        }
    }


    protected void Page_Init(object sender, EventArgs e)
    {
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            // PopulateListControl(DropDownList1);
            PopulateListControl(this.ListBox1);

            // Set the initial value if there is one
            AssignControlSelectedValues(this.ListBox1, this.DefaultMultipleValues);
        }
        this.ListBox1.AutoPostBack = this.SubjectChangedAssigned();
        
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
        var selectedValues = this.MultipleValues; 
        if (selectedValues.Count() == 0) return source;

        ParameterExpression parameterExpression = Expression.Parameter(source.ElementType, "item");
        Expression body = BuildQueryBody(parameterExpression, selectedValues);

        LambdaExpression lambda = Expression.Lambda(body, parameterExpression);
        MethodCallExpression whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { source.ElementType }, source.Expression, Expression.Quote(lambda));
        return source.Provider.CreateQuery(whereCall);
    }


    private Expression BuildQueryBody(ParameterExpression parameterExpression, string[] selectedValues)
    {

        var column = this.ForeignKeyColumn;

        Expression propertyExpression = LinqExpressionHelper.GetValue(LinqExpressionHelper.CreatePropertyExpression(parameterExpression, column.ForeignKeyNames[0]));
        TypeConverter converter = TypeDescriptor.GetConverter(column.ColumnType);


        BinaryExpression pre = BuildEqualCompareExpression(propertyExpression, selectedValues.First());

        if (selectedValues.FirstOrDefault() == NullValueString)
            pre = BuildEqualCompareExpression(propertyExpression, null);

        foreach (var value in selectedValues.Skip(1))
        {
            pre = Expression.Or(pre, BuildEqualCompareExpression(propertyExpression, value));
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
        ConstantExpression valueExpression = Expression.Constant(value);
        BinaryExpression comparison = Expression.Equal(propertyExpression, valueExpression);
        return comparison;
    }


    public new void PopulateListControl(ListControl listControl)
    {
        if (this.ForeignKeyColumn == null)
        {
            base.PopulateListControl(listControl);
            return;
        }

        listControl.Items.Clear();

        if (!this.ForeignKeyColumn.IsRequired && !this.UIHintParam_HideNotSet())
            listControl.Items.Add(new ListItem(Resources.CommonControlKeywordResource.DropdownNotSet, NullValueString));

        this.FillUpListItemCollection(this.ForeignKeyColumn, listControl.Items, this.DefaultValue);

        //listControl.AutoPostBack = this.SubjectChangedAssigned();
    }


    public override object SubjectValue
    {
        get
        {
            return this.GetMultipleValuesEntities();
            
        }
        set
        {
            var entities = value as IEnumerable;
            if (entities == null) return;

            var values = entities.Cast<object>().Select(x => this.ForeignKeyColumn.ParentTable.GetPrimaryKeyString(x)).ToArray();

            AssignControlSelectedValues(this.ListBox1, values);
            this.NotifySubjectChanged(value);
        }
    }

    protected object GetMultipleValuesEntities()
    {
        var values = this.MultipleValues;

        if (values == null || values.Count() == 0) return null;

        var results = this.GetForeignKeyReferencePropertyObjects(this.ForeignKeyColumn, null, values);

        var type2 = this.FilterHintParam_ForeignKeyPopulationFilterType();
        var name2 = this.FilterHintParam_ForeignKeyPopulationFilterFunctionName();

        if (type2 != null && name2 != null)
        {
            var defaultValues = this.GetForeignKeyReferencePropertyObjects(this.ForeignKeyColumn, null, this.DefaultMultipleValues);
            results = type2.GetMethod(name2).Invoke(null, new object[] { results, defaultValues, this.ObserveSubjects }) as IQueryable<object>;
        }

        return (results == null) ? null : results.ToList();
    }


    protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }
    protected void ListBox1_TextChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }
}
