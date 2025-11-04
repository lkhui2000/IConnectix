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
using System.Linq;
using System.Linq.Expressions;
using System.ComponentModel.Composition;


public partial class ForeignKey_EditField : ObservableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{

    [Import(typeof(IDynamicDataErrorLogger), AllowDefault = true)]
    public IDynamicDataErrorLogger ErrorLogger { get; set; }


    private static string NullValueString = "";

    public new void PopulateListControl(ListControl control)
    {
        if (this.ForeignKeyColumn == null){
            base.PopulateListControl(control);
            return;
        }

        if ((Mode == DataBoundControlMode.Insert || Mode == DataBoundControlMode.Edit) )
        {
            if (this.UIHintParam_ForeignKeyEditNotSetMeansAll())
                DropDownList1.Items.Add(new ListItem(Resources.CommonControlKeywordResource.DropdownAll, NullValueString));
            else
                DropDownList1.Items.Add(new ListItem(Resources.CommonControlKeywordResource.DropdownNotSet, NullValueString));
        }
        this.FillUpListItemCollection(this.ForeignKeyColumn, DropDownList1.Items, this.OriginalSelectedValueString);
        
        this.DropDownList1.AutoPostBack = this.SubjectChangedAssigned();        
    }



    protected void Page_Load(object sender, EventArgs e)
    {
        this.DropDownList1.Enabled = !this.Column.IsReadOnlyControl(this);
        SetUpValidator(RequiredFieldValidator1);
        SetUpValidator(DynamicValidator1);
    }

    protected override void OnDataBinding(EventArgs e)
    {
        //base.OnDataBinding(e);

        this.OriginalSelectedValueString = GetSelectedValueString();

        DropDownList1.Items.Clear();
        PopulateListControl(DropDownList1);

        string selectedValueString = GetSelectedValueString();
        AssignControlSelectedValue(selectedValueString);

        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
        //DropDownList1.Enabled = (this.Mode == DataBoundControlMode.Insert || selectedValueString == NullValueString);
    }

    public override object FieldValue
    {
        get
        {
            return base.FieldValue;
        }
        set
        {
            base.FieldValue = value;
        }
    }

    public string OriginalSelectedValueString
    {
        get {
            return this.ViewState["OriginalSelectedValueString"] as string;
        }
        set {
            this.ViewState["OriginalSelectedValueString"] = value;
        }
    }


    protected override void ExtractValues(IOrderedDictionary dictionary)
    {
        // If it's an empty string, change it to null
        string value = DropDownList1.SelectedValue;
        if (String.IsNullOrEmpty(value))
        {
            value = null;
        }

        ExtractForeignKey(dictionary, value);
    }

    public override Control DataControl
    {
        get
        {
            return DropDownList1;
        }
    }

    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }

    public override void OnSubjectChanged(object sender, SubjectChangedEventArgs e)
    {
        var lastSelected = this.DropDownList1.SelectedValue;
        this.DropDownList1.Items.Clear();
        this.PopulateListControl(this.DropDownList1);
        AssignControlSelectedValue(lastSelected);

        //var att = this.GetColumnAttribute<ObserveColumnsAttribute>();
        //att.InvokedOnChangeNotify(sender, this);
        base.OnSubjectChanged(sender, e);
    }

    private void AssignControlSelectedValue(string value)
    {
        ListItem item = DropDownList1.Items.FindByValue(value);
        if (item != null)
        {
            DropDownList1.SelectedValue = value;
        }
    }

    public override object SubjectValue
    {
        get {
            var value = this.DropDownList1.SelectedValue;
            if (value == NullValueString) return null;

            return this.GetForeignObject(this.ForeignKeyColumn, value);
        }
        set
        {
            var selected = this.ForeignKeyColumn.ParentTable.GetPrimaryKeyString(value);
            this.DropDownList1.SelectedValue = selected;
            if (!this.SubjectChangedAssigned()) return;
            this.NotifySubjectChanged(value);
        }
    }


}
