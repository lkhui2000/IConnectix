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

public partial class TextFull_EditField : ObservableFieldTemplateUserControl
    //System.Web.DynamicData.FieldTemplateUserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Column.MaxLength < 20)
        {
            TextBox1.Columns = Column.MaxLength;
        }
        TextBox1.ToolTip = Column.Description;
        TextBox1.ReadOnly = this.Column.IsReadOnlyControl(this);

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
            return ConvertEditedValue(TextBox1.Text);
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
