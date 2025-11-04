using DynamicData;
using DynamicData.WebControls;
using IConnectix.CommonLibrary.DynamicData;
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

public partial class TextFilter : ObservableQueryableFilterUserControl
    , IFieldQueryableFilterUserControlDefaultValue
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

    //public override IQueryable GetQueryable(IQueryable source)
    //{
    //    string inputValue = TextBox1.Text;
    //    if (String.IsNullOrEmpty(inputValue))
    //    {
    //        return source;
    //    }

    //    object value = Convert.ChangeType(inputValue, this.Column.ColumnType);

    //    if (DefaultValues != null)
    //    {
    //        DefaultValues[Column.Name] = value;
    //    }

    //    return ApplyEqualityFilter(source, Column.Name, value);
    //}

    //public override object SubjectValue
    //{
    //    get
    //    {
    //        var text = TextBox1.Text;

    //        if (string.IsNullOrEmpty(text)) return null;

    //        return Convert.ChangeType(text, this.Column.ColumnType);
    //    }
    //    set
    //    {
    //        this.TextBox1.Text = this.Column.FormatEditValue(value);
    //        this.NotifySubjectChanged(value);
    //    }
    //}


    public override IQueryable GetQueryable(IQueryable source)
    {
        string hiddenValue = TextBox1.Text;

        if (String.IsNullOrEmpty(hiddenValue))
        {
            return source;
        }

        if (this.Column is MetaForeignKeyColumn) {
            return this.GetQueryableWithMetaForeignKeyColumn(source, hiddenValue);
        }
        else {
            return this.GetQueryableWithMetaColumn(source, hiddenValue);
        }
    }

    public IQueryable GetQueryableWithMetaColumn(IQueryable source, string value)
    {
        object obj = Convert.ChangeType(value, this.Column.ColumnType);

        if (DefaultValues != null)
        {
            DefaultValues[Column.Name] = obj;
        }

        return ApplyEqualityFilter(source, Column.Name, obj);
    }

    public IQueryable GetQueryableWithMetaForeignKeyColumn(IQueryable source, string values)
    {
        var fk = this.Column as MetaForeignKeyColumn;
        IDictionary dict = new Hashtable();
        fk.ExtractForeignKey(dict, values);
        foreach (DictionaryEntry entry in dict)
        {
            string key = (string)entry.Key;
            if (DefaultValues != null)
            {
                DefaultValues[key] = entry.Value;
            }
            source = ApplyEqualityFilter(source, fk.GetFilterExpression(key), entry.Value);
        }
        return source;
    }

    public override object SubjectValue
    {
        get
        {
            var values = TextBox1.Text;
            if (string.IsNullOrEmpty(values)) return null;

            if (this.Column is MetaForeignKeyColumn)
            {
                return this.GetForeignKeyObject(this.Column as MetaForeignKeyColumn, (!this.IsPostBack ? DefaultValue : values));
            }

            return Convert.ChangeType(values, this.Column.ColumnType);
        }
        set
        {

            if (this.Column is MetaForeignKeyColumn)
            {
                var c = this.Column as MetaForeignKeyColumn;
                var selected = c.ParentTable.GetPrimaryKeyString(value);
                this.TextBox1.Text = selected;
                goto notify;
            }

            this.TextBox1.Text = this.Column.FormatEditValue(value);

        notify:
            this.NotifySubjectChanged(value);
        }
    }

    protected void TextBox1_TextChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }

    public void SetForeignKeyValue(string value)
    {
        this.TextBox1.Text = value;
    }


}