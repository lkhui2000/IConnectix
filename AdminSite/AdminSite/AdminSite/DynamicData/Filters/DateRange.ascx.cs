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
using System.Text.RegularExpressions;
using System.ComponentModel.Composition;
using DynamicData;

public partial class DateRangeFilter : CustomQueryableFilterUserControl //System.Web.DynamicData.QueryableFilterUserControl
{
    private const string FORMAT_DATE = "yyyy-MM-dd";

    private const string FORMAT_DATETIME = "yyyy-MM-dd HH:mm:ss";




    [Import(typeof(IDynamicDataTimezoneOffsetProvider), AllowDefault = true)]
    public IDynamicDataTimezoneOffsetProvider TimezoneOffsetProvider { get; set; }


    public string DateFrom
    {
        get { return txbDateFrom.Text; }
    }

    public string DateTo
    {
        get { return txbDateTo.Text; }
    }

    public override Control FilterControl
    {
        get
        {
            return txbDateFrom;
        }
    }

    protected override void OnInit(EventArgs e)
    {
        DependencyComposer.Compose(this);
        base.OnInit(e);
    }

    protected void Page_Init(object sender, EventArgs e)
    {

        var dataFormat = this.GetDatetimeFormat();
        var format = this.GetDatetimePickerFormat();
        var includeTime = this.FilterHintParam_DateRangeIncludeTime();
        var timezoneOffset = this.GetTimezoneOffset();

        //var referEnvTimezone = this.FilterHintParam_DateRangeReferEnvironmentTimezone();

        txbDateFrom.Attributes.Add("data-datetimepicker", "format:'" + format + "'");
        txbDateTo.Attributes.Add("data-datetimepicker", "format:'" + format + "'");

        if (!Column.ColumnType.Equals(typeof(DateTime)))
            throw new InvalidOperationException(String.Format("A date range filter was loaded for column '{0}' but the column has an incompatible type '{1}'.", Column.Name, Column.ColumnType));

        if (DefaultValue != null)
        {
            var d = Convert.ToDateTime(DefaultValue);
            this.txbDateFrom.Text = d.ToString(dataFormat);
            this.txbDateTo.Text = d.ToString(dataFormat);
        }

        var required = this.FilterHintParam_DateRangeRequired();
        var preset = this.FilterHintParam_DateRangePreset();

        if (required || preset != DateRangeOption.NotSet)
        {
            var today = DateTime.UtcNow.AddMinutes(timezoneOffset).Date;
            var datetuple = (preset == DateRangeOption.NotSet ? new Tuple<DateTime, DateTime>(today, today) : preset.GetDateRange(today));

            this.txbDateFrom.Text = datetuple.Item1.ToString(dataFormat);
            this.txbDateTo.Text = datetuple.Item2.AddDays(includeTime ? 1 : 0).ToString(dataFormat);
        }

        SetupValidators();
    }

    public void SetupValidators()
    {
        var dataFormat = this.GetDatetimeFormat();
        var format = this.GetDatetimePickerFormat();

        var dayRange = this.FilterHintParam_DateRangeDayRange();
        var monthRange = this.FilterHintParam_DateRangeMonthRange();

        var range = (dayRange != 0 ? dayRange : monthRange);
        if (range != 0)
        {
            DateTime dateFrom = DateTime.MinValue;
            DateTime dateTo = DateTime.MaxValue;
            if (!string.IsNullOrEmpty(this.txbDateFrom.Text) && DateTime.TryParse(this.txbDateFrom.Text, out dateFrom))
            {
                //var dateFrom = Convert.ToDateTime(this.txbDateFrom.Text);
                this.rvBothDate.MinimumValue = dateFrom.ToString(dataFormat);
                this.rvBothDate.MaximumValue = ((dayRange != 0) ? dateFrom.AddDays(range) : dateFrom.AddMonths(range)).ToString(dataFormat);
            }

            if (!string.IsNullOrEmpty(this.txbDateTo.Text) && DateTime.TryParse(this.txbDateTo.Text, out dateTo))
            {
                //var dateTo = Convert.ToDateTime(this.txbDateTo.Text);
                this.rvBothDate.MaximumValue = dateTo.ToString(dataFormat);
                this.rvBothDate.MinimumValue = ((dayRange != 0) ? dateTo.AddDays(-range) : dateTo.AddMonths(-range)).ToString(dataFormat);
            }
        }
        var required = this.FilterHintParam_DateRangeRequired();

        this.rfvDateFrom.Enabled = required;
        this.rfvDateTo.Enabled = required;
        this.rvBothDate.Enabled = (range != 0);


        this.rfvDateFrom.ErrorMessage = string.Format(this.GetLocalResourceObject("RequiredDateFrom") as string, this.Column.DisplayName);
        this.rfvDateTo.ErrorMessage = string.Format(this.GetLocalResourceObject("RequiredDateTo") as string, this.Column.DisplayName);
        this.rvBothDate.ErrorMessage = string.Format(this.GetLocalResourceObject(dayRange != 0 ? "DateDayRange" : "DateMonthRange") as string, dayRange != 0 ? dayRange : monthRange);
        this.cvDateFromDateTo.ErrorMessage = this.GetLocalResourceObject("DateCompareLessThanEqual") as string;
        this.rvDateFrom.ErrorMessage = String.Format(this.GetLocalResourceObject("DataTypeDateFrom") as string, this.Column.DisplayName);
        this.rvDateTo.ErrorMessage = String.Format(this.GetLocalResourceObject("DataTypeDateTo") as string, this.Column.DisplayName);
    }






    public override IQueryable GetQueryable(IQueryable source)
    {
        if (String.IsNullOrEmpty(DateFrom) && String.IsNullOrEmpty(DateTo))
            return source;

        ParameterExpression parameterExpression = Expression.Parameter(source.ElementType, "item");
        Expression body = BuildQueryBody(parameterExpression);

        LambdaExpression lambda = Expression.Lambda(body, parameterExpression);
        MethodCallExpression whereCall = Expression.Call(typeof(Queryable), "Where", new Type[] { source.ElementType }, source.Expression, Expression.Quote(lambda));
        return source.Provider.CreateQuery(whereCall);
    }



    private Expression BuildQueryBody(ParameterExpression parameterExpression)
    {
        bool includeTime = this.FilterHintParam_DateRangeIncludeTime();
        var timezoneOffset = -this.GetTimezoneOffset();

        Expression propertyExpression = LinqExpressionHelper.GetValue(LinqExpressionHelper.CreatePropertyExpression(parameterExpression, Column.Name));
        TypeConverter converter = TypeDescriptor.GetConverter(Column.ColumnType);
        if (String.IsNullOrEmpty(DateFrom))
        {
            return BuildCompareExpression(propertyExpression, ((DateTime)converter.ConvertFromString(DateTo)).AddDays(includeTime ? 0 : 1).AddMinutes(timezoneOffset), Expression.LessThan);
        }

        if (String.IsNullOrEmpty(DateTo))
        {
            return BuildCompareExpression(propertyExpression, ((DateTime)converter.ConvertFromString(DateFrom)).AddMinutes(timezoneOffset), Expression.GreaterThanOrEqual);
        }

        BinaryExpression minimumComparison = BuildCompareExpression(propertyExpression, ((DateTime)converter.ConvertFromString(DateFrom)).AddMinutes(timezoneOffset), Expression.GreaterThanOrEqual);
        BinaryExpression maximumComparison = BuildCompareExpression(propertyExpression, ((DateTime)converter.ConvertFromString(DateTo)).AddDays(includeTime ? 0 : 1).AddMinutes(timezoneOffset), Expression.LessThan);
        return Expression.AndAlso(minimumComparison, maximumComparison);
    }


    private BinaryExpression BuildCompareExpression(Expression propertyExpression, object value, Func<Expression, Expression, BinaryExpression> comparisonFunction)
    {
        ConstantExpression valueExpression = Expression.Constant(value);
        BinaryExpression comparison = comparisonFunction(propertyExpression, valueExpression);
        return comparison;
    }

    protected void txbDateFrom_TextChanged(object sender, EventArgs e)
    {
        this.SetupValidators();
    }
    protected void txbDateTo_TextChanged(object sender, EventArgs e)
    {
        this.SetupValidators();
    }

    private string GetDatetimePickerFormat()
    {
        var format = this.GetDatetimeFormat();
        format = format.Replace("tt", "A").Replace("TT", "A").Replace("y", "Y").Replace("d", "D");

        return format;
    }

    private string GetDatetimeFormat()
    {
        var includeTime = this.FilterHintParam_DateRangeIncludeTime();
        return includeTime ? FORMAT_DATETIME: FORMAT_DATE;
    }

    private int GetTimezoneOffset()
    {
        var referEnvTimezone = this.FilterHintParam_DateRangeReferEnvironmentTimezone();
        if (this.TimezoneOffsetProvider != null)
            return referEnvTimezone ? this.TimezoneOffsetProvider.GetEnvironmentTimezoneOffset() : 0;
        return 0;
    }

}