using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;
using System.ComponentModel;

public partial class DecimalField : System.Web.DynamicData.FieldTemplateUserControl
{
    public override string FieldValueString
    {
        get
        {
            var percentageMode = this.UIHintParam_DecimalInPercentage();
            if (!percentageMode || this.FieldValue ==null)
                return base.FieldValueString;
            else {
                var value = Convert.ToDouble(this.FieldValue);
                return this.FormattingOptions.FormatValue(value * 100);
            }
        }
    }


    public override Control DataControl
    {
        get
        {
            return Literal1;
        }
    }


    private object GetDoubleFieldValue
    {
        get
        {
            var value = this.FieldValue;
            var c = TypeDescriptor.GetConverter(this.Column.ColumnType);
            if (value == null)
                return null;
            return c.ConvertFrom(value);
        }
    }

    



}
