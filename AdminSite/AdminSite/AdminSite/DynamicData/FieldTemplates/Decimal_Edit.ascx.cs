using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DynamicData;
using System.ComponentModel;

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;

public partial class Decimal_EditField : ObservableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        TextBox1.ToolTip = Column.Description;
        TextBox1.ReadOnly = this.UIHintParam_TextIsReadOnly() || this.Column.IsReadOnlyControl(this); 
        TextBox1.AutoPostBack = this.SubjectChangedAssigned();

        SetUpValidator(RequiredFieldValidator1);
        SetUpValidator(CompareValidator1);
        SetUpValidator(RegularExpressionValidator1);
        SetUpValidator(RangeValidator1);
        SetUpValidator(DynamicValidator1);
    }

    protected override void ExtractValues(IOrderedDictionary dictionary)
    {
        var percentageMode = this.UIHintParam_DecimalInPercentage();
        if (!percentageMode)
            dictionary[Column.Name] = ConvertEditedValue(TextBox1.Text);
        else {
            var value = Convert.ToDouble(ConvertEditedValue(TextBox1.Text));
            dictionary[Column.Name] = ConvertEditedValue((value / 100).ToString());
            //var value = Convert.ToDouble(this.SubjectValue);
            //dictionary[Column.Name] = ConvertEditedValue((value / 100).ToString());
        }
    }

    public override Control DataControl
    {
        get
        {
            return TextBox1;
        }
    }

    public override string FieldValueEditString
    {
        get
        {
            var percentageMode = this.UIHintParam_DecimalInPercentage();
            if (!percentageMode || this.FieldValue == null)
                return base.FieldValueEditString;
            else {
                var value = Convert.ToDouble(this.FieldValue) * 100;
                return this.FormattingOptions.FormatEditValue(value);
            }
        }
    }

    public override object SubjectValue
    {
        get {
            var value = TextBox1.Text;
            if (string.IsNullOrEmpty(value)) return null;

            //double input = 0;
            //if (!double.TryParse(value, out input)) return null;

            //var percentageMode = this.UIHintParam_DecimalInPercentage();
            //if (typeof(decimal) == this.Column.ColumnType) {
            //    return (decimal)(percentageMode ? input : input / 100);
            //}


            dynamic o = this.ConvertToColumnTypeObject(value);
            if (o == null) return null;

            var percentageMode = this.UIHintParam_DecimalInPercentage();
            return percentageMode ? o / 100 : o;

            //dynamic num = this.ConvertToColumnTypeObject(value);
            //dynamic result = num / 100;


            //var percentageMode = this.UIHintParam_DecimalInPercentage();

            //if (percentageMode)
                //return this.ConvertToColumnTypeObject((decimal)(num / 100));

            
            //return this.ConvertToColumnTypeObject((!percentageMode ? num : num / 100));

            //Convert.ToDouble()
        }

        set {
            dynamic v = this.ConvertToColumnTypeObject(value);
            var percentageMode = this.UIHintParam_DecimalInPercentage();

            //double num = v * (percentageMode ? 100 : 1);

            this.TextBox1.Text = this.FormattingOptions.FormatEditValue((object)(v * (percentageMode ? 100 : 1)));
            this.NotifySubjectChanged(v * (percentageMode ? 100 : 1));

            //this.TextBox1.Text = this.FormattingOptions.FormatEditValue((Convert.ToDouble(value) * (percentageMode ? 100 : 1)));
            //this.NotifySubjectChanged((Convert.ToDouble(value) * (percentageMode ? 100 : 1)));
        }
    }


    public object GGGG(string text)
    {
        var c = TypeDescriptor.GetConverter(this.Column.ColumnType);

        return c.ConvertFromString(text);
        //c.CanConvertTo()
        //c.CanConvertTo()

        //this.Column.Prop
    }
    protected void TextBox1_TextChanged(object sender, EventArgs e)
    {
        this.NotifySubjectChanged(this.SubjectValue);
    }
}
