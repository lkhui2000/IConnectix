using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using IConnectix.CommonLibrary.Helpers;
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;

public partial class Names_EditField : ObservableFieldTemplateUserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        TextBox1.ReadOnly = this.Column.IsReadOnlyControl(this);
        TextBox2.ReadOnly = this.Column.IsReadOnlyControl(this);
        SetUpValidator(RequiredFieldValidator1);
        SetUpValidator(RegularExpressionValidator1);

    }

    protected override void OnDataBinding(EventArgs e)
    {
        base.OnDataBinding(e);
        if (Mode == DataBoundControlMode.Edit)
        {
            /* Parse the string*/
            if (!String.IsNullOrEmpty(FieldValueString))
            {
                var val = this.Server.HtmlDecode(FieldValueString);
                TextBox1.Text = NamesField.GetCurrentCultureValue(val, "", "en-us");
                TextBox2.Text = NamesField.GetCurrentCultureValue(val, "", "zh-cn");
            }
        }
    }

    protected override void ExtractValues(IOrderedDictionary dictionary)
    {
        string SavedName = String.Format("en-us={0};zh-cn={1};", NamesField.EscapeValue(TextBox1.Text.Trim()), NamesField.EscapeValue(TextBox2.Text.Trim()));
        dictionary[Column.Name] = ConvertEditedValue(SavedName);
    }








    public override object SubjectValue
    {
        get {
            string SavedName = String.Format("en-us={0};zh-cn={1};", NamesField.EscapeValue(TextBox1.Text.Trim()), NamesField.EscapeValue(TextBox2.Text.Trim()));
            return ConvertEditedValue(SavedName);
        }
        set {
            var val = this.Server.HtmlDecode(value as string);
            TextBox1.Text = NamesField.GetCurrentCultureValue(val, "", "en-us");
            TextBox2.Text = NamesField.GetCurrentCultureValue(val, "", "zh-cn");
            this.NotifySubjectChanged(value);
        }
    }
}
