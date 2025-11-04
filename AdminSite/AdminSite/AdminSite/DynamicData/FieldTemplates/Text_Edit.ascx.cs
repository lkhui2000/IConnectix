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

public partial class Text_EditField : ObservableFieldTemplateUserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Column.MaxLength < 20)
        {
            TextBox1.Columns = Column.MaxLength;
        }
        TextBox1.ToolTip = Column.Description;
        TextBox1.AutoPostBack = this.SubjectChangedAssigned();
        TextBox1.ReadOnly = this.Column.IsReadOnlyControl(this);
        TextBox1.TextMode = this.UIHintParam_TextMode();
        TextBox1.Rows = this.UIHintParam_TextRows();



        SetUpValidator(RequiredFieldValidator1);
        SetUpValidator(RegularExpressionValidator1);
        SetUpValidator(DynamicValidator1);
    }

    protected override void OnDataBinding(EventArgs e)
    {
        base.OnDataBinding(e);
        if (Column.MaxLength > 0)
        {
            TextBox1.MaxLength = Math.Max(FieldValueEditString.Length, Column.MaxLength);
        }
    }

    protected override void ExtractValues(IOrderedDictionary dictionary)
    {
        dictionary[Column.Name] = ConvertEditedValue(TextBox1.Text);
        
    }


    public override Control DataControl
    {
        get
        {
            return TextBox1;
        }
    }


    public override object SubjectValue
    {
        get {
            var c = TypeDescriptor.GetConverter(this.Column.ColumnType);
            if (string.IsNullOrEmpty(this.TextBox1.Text))
                return null;
            return c.ConvertFrom(this.TextBox1.Text);
        }

        set
        {
            this.TextBox1.Text = this.FormattingOptions.FormatEditValue(value);
            this.NotifySubjectChanged(value);
        }

        
    }
    protected void TextBox1_TextChanged(object sender, EventArgs e)
    {
        this.NotifySubjectChanged(this.SubjectValue);
    }
}
