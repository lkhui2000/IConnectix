using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using System.Linq.Expressions;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DynamicData;
using System.Collections.Generic;
using System.Collections;
using DynamicData;
using System.ComponentModel;


public partial class ForeignKeyText_EditField : ObservableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Column.MaxLength < 20)
        {
            TextBox1.Columns = Column.MaxLength;
        }
        TextBox1.ToolTip = Column.Description;
        TextBox1.TextMode = this.UIHintParam_TextMode();
        TextBox1.Rows = this.UIHintParam_TextRows();
        TextBox1.AutoPostBack = this.SubjectChangedAssigned();
        TextBox1.ReadOnly = this.Column.IsReadOnlyControl(this);

        SetUpValidator(RequiredFieldValidator1);
        SetUpValidator(RegularExpressionValidator1);
        SetUpValidator(DynamicValidator1);
        SetUpCustomValidator(TextReferenceValidator);

    }

    protected override void OnDataBinding(EventArgs e)
    {
        base.OnDataBinding(e);

        this.OriginalValueString = this.GetSelectedValueString();
    }
    
    protected override void ExtractValues(IOrderedDictionary dictionary)
    {
        var entity = this.GetReferenceEntity(this.TextBox1.Text);

        if (entity == null)
        {
            ExtractForeignKey(dictionary, null);
            return;
        }

        var values = this.ForeignKeyColumn.ParentTable.GetPrimaryKeyValues(entity);
        ExtractForeignKey(dictionary, String.Join(",", values.ToArray()));
    }

    //protected object GetReferenceEntity()
    //{
    //    var text = TextBox1.Text;

    //    if (string.IsNullOrEmpty(text)) return null;

    //    var referencePropertyName = this.UIHintParam_ForeignKeyTextPropertyName();
    //    var type = typeof(ObservableFieldTemplateUserControlExtension);

    //    var method = type.GetMethod("GetTableObjects").MakeGenericMethod(this.ForeignKeyColumn.ParentTable.EntityType);
    //    var results = method.Invoke(null, new object[] { this, this.ForeignKeyColumn.ParentTable, referencePropertyName, text });

        
    //    var type2 = this.UIHintParam_ForeignKeyPopulationFilterType();
    //    var name2 = this.UIHintParam_ForeignKeyPopulationFilterFunctionName();

    //    var original = this.GetForeignObject(this.ForeignKeyColumn, this.OriginalValueString);

    //    if (type2 != null && !string.IsNullOrEmpty(name2))
    //        results = type2.GetMethod(name2).Invoke(null, new object[] { results, original, this.ObserveSubjects });

    //    return (results == null) ? null : (results as IQueryable<object>).FirstOrDefault();
    //}

    protected object GetReferenceEntity(string value = null)
    {
        if (string.IsNullOrEmpty(value)) return null;

        var referencePropertyName = this.UIHintParam_ForeignKeyTextPropertyName();
        var type = typeof(ObservableFieldTemplateUserControlExtension);

        var method = type.GetMethod("GetTableObjects").MakeGenericMethod(this.ForeignKeyColumn.ParentTable.EntityType);
        var results = method.Invoke(null, new object[] { this, this.ForeignKeyColumn.ParentTable, referencePropertyName, value });


        var type2 = this.UIHintParam_ForeignKeyPopulationFilterType();
        var name2 = this.UIHintParam_ForeignKeyPopulationFilterFunctionName();

        var original = this.GetForeignObject(this.ForeignKeyColumn, this.OriginalValueString);

        if (type2 != null && !string.IsNullOrEmpty(name2))
            results = type2.GetMethod(name2).Invoke(null, new object[] { results, original, this.ObserveSubjects });

        return (results == null) ? null : (results as IQueryable<object>).FirstOrDefault();
    }



    public override Control DataControl
    {
        get
        {
            return TextBox1;
        }
    }


    private void SetUpCustomValidator(CustomValidator validator)
    {
        TextReferenceValidator.Enabled = true;
        TextReferenceValidator.ErrorMessage = HttpUtility.HtmlEncode(String.Format(Resources.CommonErrorMessageResource.TextReferecne, this.Column.DisplayName));
    }


    protected void TextReferenceValidator_ServerValidate(object source, ServerValidateEventArgs args)
    {
        if (string.IsNullOrEmpty(args.Value)) args.IsValid = true;
        var entity = this.GetReferenceEntity(this.TextBox1.Text);
        args.IsValid = entity != null;
    }

    public override string FieldValueEditString
    {
        get
        {
            object obj = null;

            if (this.Mode == DataBoundControlMode.Insert)
            {
                var passedInValue = this.GetSelectedValueString();
                obj = this.ForeignKeyColumn.ParentTable.GetTableObject(passedInValue);

            }
            else {
                if (this.FieldValue != null)
                    obj = this.FieldValue;
            }

            if (obj == null) return null;

            var property = this.UIHintParam_ForeignKeyTextPropertyName();
            return this.ForeignKeyColumn.ParentTable.EntityType.GetProperty(property).GetValue(obj).ToString();

        }
    }
    

    public override void OnSubjectChanged(object sender, SubjectChangedEventArgs e)
    {
        var att = this.GetColumnAttribute<ObserveColumnsAttribute>();
        att.InvokedOnChangeNotify(sender, this);
    }

    public override object SubjectValue
    {
        get {
            return this.GetReferenceEntity(this.TextBox1.Text);
        }
        set {
            this.TextBox1.Text = GetObjectPropertyValue(value);
            this.NotifySubjectChanged(value);
        }
    }

    protected string GetObjectPropertyValue(object o)
    {
        var referencePropertyName = this.UIHintParam_ForeignKeyTextPropertyName();
        return o.GetType().GetProperty(referencePropertyName).GetValue(o).ToString();
    }

    protected void TextBox1_TextChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }

    private string OriginalValueString
    {
        get
        {
            return this.ViewState["OriginalValueString"] as string;
        }
        set
        {
            this.ViewState["OriginalValueString"] = value;
        }
    }
}
