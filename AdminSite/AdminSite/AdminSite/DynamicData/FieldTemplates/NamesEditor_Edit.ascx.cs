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

public partial class NamesEditor_EditField : FieldTemplateUserControl // ObservableFieldTemplateUserControl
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
            if (!String.IsNullOrEmpty(FieldValueString))
            {
                var val = this.Server.HtmlDecode(FieldValueString);
                TextBox1.Text = NamesEditorField.GetCurrentCultureValue(val, "", "en-us");
                TextBox2.Text = NamesEditorField.GetCurrentCultureValue(val, "", "zh-cn");

                //TextBox1.Text = Server.HtmlDecode(NamesEditorField.GetCurrentCultureValue(val, "", "en-us"));
                //TextBox2.Text = Server.HtmlDecode(NamesEditorField.GetCurrentCultureValue(val, "", "zh-cn"));
            }
        }
    }

    protected override void ExtractValues(IOrderedDictionary dictionary)
    {
        string SavedName = String.Format("en-us={1}{0}zh-cn={2}", NamesEditorField.separator
            , NamesEditorField.EscapeValue(Server.HtmlDecode(TextBox1.Text.Trim()))
            , NamesEditorField.EscapeValue(Server.HtmlDecode(TextBox2.Text.Trim()))
            );
        dictionary[Column.Name] = ConvertEditedValue(SavedName);
    }



    //public override string FieldValueEditString
    //{
    //    get
    //    {
    //        return HtmlBRRemove(base.FieldValueEditString);
    //        //return base.FieldValueEditString;
    //    }
    //}




    //public override object SubjectValue
    //{
    //    get {
    //        string SavedName = String.Format("en-us={1}{0}zh-cn={2};", NamesEditorField.separator, NamesEditorField.EscapeValue(TextBox1.Text.Trim()), NamesEditorField.EscapeValue(TextBox2.Text.Trim()));
    //        return ConvertEditedValue(SavedName);
    //    }
    //    set {
    //        var val = this.Server.HtmlDecode(value as string);
    //        TextBox1.Text = NamesEditorField.GetCurrentCultureValue(val, "", "en-us");
    //        TextBox2.Text = NamesEditorField.GetCurrentCultureValue(val, "", "zh-cn");
    //        this.NotifySubjectChanged(value);
    //    }
    //}
}
