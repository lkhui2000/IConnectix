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

public partial class MultilineText_EditField : ObservableFieldTemplateUserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        TextBox1.MaxLength = Column.MaxLength;
        TextBox1.ToolTip = Column.Description;
        TextBox1.AutoPostBack = this.SubjectChangedAssigned();
        TextBox1.ReadOnly = this.Column.IsReadOnlyControl(this);

        SetUpValidator(RequiredFieldValidator1);
        SetUpValidator(RegularExpressionValidator1);
        SetUpValidator(DynamicValidator1);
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
