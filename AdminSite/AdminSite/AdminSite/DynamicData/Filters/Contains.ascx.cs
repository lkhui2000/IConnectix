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
using NotAClue.Web.DynamicData;
using IConnectix.CommonLibrary.DynamicData;

public partial class ContainsFilter : CustomQueryableFilterUserControl //System.Web.DynamicData.QueryableFilterUserControl
{
    public override Control FilterControl
    {
        get
        {
            return TextBox1;
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        this.SetupValdidator(this.NumberRangeValidator);

        if (DefaultValue != null)
            TextBox1.Text = DefaultValue;

        if (!Page.IsPostBack)
        {
        }
    }

    protected void SetupValdidator(RangeValidator v)
    {
        var dic = new Dictionary<Type, ValidationDataType>(){
            {typeof(Double), ValidationDataType.Double },
            {typeof(Int64), ValidationDataType.Double },
            {typeof(Int32), ValidationDataType.Integer},
            {typeof(Decimal), ValidationDataType.Currency },
        };

        if (dic.Keys.Contains(this.Column.ColumnType))
        {
            v.ErrorMessage = String.Format(Resources.CommonErrorMessageResource.DataType, this.Column.DisplayName);
            v.Type = dic[this.Column.ColumnType];
            v.Enabled = true;
        }
    }

    public override IQueryable GetQueryable(IQueryable source)
    {
        if (String.IsNullOrEmpty(TextBox1.Text))
            return source;

        object value = TextBox1.Text;
        if (DefaultValues != null)
            DefaultValues[Column.Name] = value;

        var whereCall = LinqExpressionHelper.BuildCustomQuery(
            source,
            Column.Table,
            Column,
            TextBox1.Text,
            QueryType.Contains);

        return source.Provider.CreateQuery(whereCall);
    }

}