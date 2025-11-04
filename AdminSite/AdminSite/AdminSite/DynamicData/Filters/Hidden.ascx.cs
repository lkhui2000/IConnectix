using DynamicData;
using DynamicData.WebControls;
using IConnectix.CommonLibrary.DynamicData;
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

public partial class HiddenFilter : ObservableQueryableFilterUserControl
    , IFieldQueryableFilterUserControlDefaultValue
    
{
    public override Control FilterControl
    {
        get
        {
            return HiddenField1;
        }
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        if (DefaultValue != null)
            HiddenField1.Value = DefaultValue;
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
        string hiddenValue = HiddenField1.Value;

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
            var values = HiddenField1.Value;
            if (string.IsNullOrEmpty(values)) return null;

            if (this.Column is MetaForeignKeyColumn) {
                return this.GetForeignKeyObject(this.Column as MetaForeignKeyColumn, (!this.IsPostBack ? DefaultValue ?? values : values));
            }

            return Convert.ChangeType(values, this.Column.ColumnType);
        }
        set
        {
            
            if (this.Column is MetaForeignKeyColumn) {
                var c = this.Column as MetaForeignKeyColumn;
                var selected = c.ParentTable.GetPrimaryKeyString(value);
                this.HiddenField1.Value = selected;
                goto notify;
            }

            this.HiddenField1.Value = this.Column.FormatEditValue(value);
            
        notify:
            this.NotifySubjectChanged(value);
        }
    }


    public void SetForeignKeyValue(string value)
    {
        this.HiddenField1.Value = value;
    }
}