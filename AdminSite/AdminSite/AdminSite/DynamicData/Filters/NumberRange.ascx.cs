using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;
using NotAClue.Web.DynamicData;
using IConnectix.CommonLibrary.DynamicData;

using DynamicData.WebControls;

public partial class NumberRangeFilter : CustomQueryableFilterUserControl //System.Web.DynamicData.QueryableFilterUserControl
{
    public string NumberFrom
    {
        get { return txtNumberFrom.Text; }
    }

    public string NumberTo
    {
        get { return txtNumberTo.Text; }
    }

    public override Control FilterControl
    {
        get
        {
            return txtNumberFrom;
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {

        if (DefaultValue != null && !Page.IsPostBack) 
        {
            var d = Convert.ToDouble(DefaultValue);
            this.txtNumberFrom.Text = this.Column.FormatEditValue(d);
            this.txtNumberTo.Text = this.Column.FormatEditValue(d);
        }
        
        SetupValidators();
    }

    public void SetupValidators()
    {
        //var dayRange = this.FilterHintParam_DateRangeDayRange();
        //var monthRange = this.FilterHintParam_DateRangeMonthRange();

        //var range = (dayRange != 0 ? dayRange : monthRange);
        //if (range != 0)
        //{
        //    if (!string.IsNullOrEmpty(this.txtNumberFrom.Text))
        //    {
        //        var dateFrom = Convert.ToDateTime(this.txtNumberFrom.Text);
        //    }

        //    if (!string.IsNullOrEmpty(this.txtNumberTo.Text))
        //    {
        //        var dateTo = Convert.ToDateTime(this.txtNumberTo.Text);
        //    }
        //}
        //var required = this.FilterHintParam_DateRangeRequired();

        //this.cvNumberFromNumberTo.ErrorMessage = string.Format(this.GetLocalResourceObject("NumberFromAndToCompare") as string, this.Column.DisplayName);
    }


    public override IQueryable GetQueryable(IQueryable source)
    {
        if (String.IsNullOrEmpty(NumberFrom) && String.IsNullOrEmpty(NumberTo))
            return source;

        ParameterExpression parameterExpression = Expression.Parameter(source.ElementType, "item");
        Expression body = BuildQueryBody(parameterExpression);

        LambdaExpression lambda = Expression.Lambda(body, parameterExpression);
        MethodCallExpression whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { source.ElementType }, source.Expression, Expression.Quote(lambda));
        return source.Provider.CreateQuery(whereCall);
    }

    private Expression BuildQueryBody(ParameterExpression parameterExpression)
    {
        Expression propertyExpression = LinqExpressionHelper.GetValue(LinqExpressionHelper.CreatePropertyExpression(parameterExpression, Column.Name));
        TypeConverter converter = TypeDescriptor.GetConverter(Column.ColumnType);

        if (String.IsNullOrEmpty(NumberFrom))
        {
            return BuildCompareExpression(propertyExpression, converter.ConvertFromString(NumberTo), Expression.LessThanOrEqual);
        }

        if (String.IsNullOrEmpty(NumberTo))
        {
            return BuildCompareExpression(propertyExpression, converter.ConvertFromString(NumberFrom), Expression.GreaterThanOrEqual);
        }

        BinaryExpression minimumComparison = BuildCompareExpression(propertyExpression, converter.ConvertFromString(NumberFrom), Expression.GreaterThanOrEqual);
        BinaryExpression maximumComparison = BuildCompareExpression(propertyExpression, converter.ConvertFromString(NumberTo), Expression.LessThanOrEqual);
        return Expression.AndAlso(minimumComparison, maximumComparison);
    }

    private BinaryExpression BuildCompareExpression(Expression propertyExpression, object value, Func<Expression, Expression, BinaryExpression> comparisonFunction)
    {
        ConstantExpression valueExpression = Expression.Constant(value);
        BinaryExpression comparison = comparisonFunction(propertyExpression, valueExpression);
        return comparison;
    }
    protected void txtNumberFrom_TextChanged(object sender, EventArgs e)
    {
        //this.SetupValidators();
    }
    protected void txtNumberTo_TextChanged(object sender, EventArgs e)
    {
        //this.SetupValidators();
    }
}