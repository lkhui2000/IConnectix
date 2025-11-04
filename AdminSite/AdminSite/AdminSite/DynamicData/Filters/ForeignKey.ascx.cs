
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

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.DataAnnotations;
using DynamicData;

public partial class ForeignKeyFilter : ObservableQueryableFilterUserControl  
{
    private const string NullValueString = "[null]";
    private const string EmptyAllString = "";


    public new void PopulateListControl(ListControl listControl)
    {
        if (this.ForeignKeyColumn == null)
        {
            base.PopulateListControl(listControl);
            return;
        }

        listControl.Items.Clear();

        listControl.Items.Add(new ListItem(Resources.CommonControlKeywordResource.DropdownAll, EmptyAllString));

        if (!Column.IsRequired && !this.UIHintParam_HideNotSet())
            listControl.Items.Add(new ListItem(Resources.CommonControlKeywordResource.DropdownNotSet, NullValueString));

        this.FillUpListItemCollection(this.ForeignKeyColumn, listControl.Items, this.DefaultValue);

        listControl.AutoPostBack = this.SubjectChangedAssigned();
    }


    public MetaForeignKeyColumn ForeignKeyColumn
    {
        get
        {
            return (MetaForeignKeyColumn)base.Column;
        }
    }



    private void AssignControlSelectedValue(string value)
    {
        ListItem item = DropDownList1.Items.FindByValue(value);
        if (item != null)
        {
            DropDownList1.SelectedValue = value;
        }
    }


    private string GetSelectedValueString()
    {
        return DropDownList1.SelectedValue;
    }


    public override Control FilterControl
    {
        get
        {
            return DropDownList1;
        }
    }


    protected void Page_Init(object sender, EventArgs e)
    {

    }


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            PopulateListControl(DropDownList1);

            // Set the initial value if there is one
            string initialValue = DefaultValue;
            if (!String.IsNullOrEmpty(initialValue))
            {
                AssignControlSelectedValue(initialValue);
            }
        }
        this.DropDownList1.AutoPostBack = this.SubjectChangedAssigned();
    }


    public override IQueryable GetQueryable(IQueryable source)
    {
        string selectedValue = DropDownList1.SelectedValue;
        if (String.IsNullOrEmpty(selectedValue) || selectedValue == EmptyAllString)
        {
            return source;
        }

        if (selectedValue == NullValueString)
        {
            return ApplyEqualityFilter(source, ForeignKeyColumn.Name, null);
        }

        IDictionary dict = new Hashtable();
        ForeignKeyColumn.ExtractForeignKey(dict, selectedValue);
        foreach (DictionaryEntry entry in dict)
        {
            string key = (string)entry.Key;
            if (DefaultValues != null)
            {
                DefaultValues[key] = entry.Value;
            }
            source = ApplyEqualityFilter(source, ForeignKeyColumn.GetFilterExpression(key), entry.Value);
        }
        return source;
    }


    public override object SubjectValue
    {
        get
        {
            var value = this.DropDownList1.SelectedValue;
            if (value == NullValueString) return null;
            
            return this.GetForeignKeyObject(this.ForeignKeyColumn, (value == EmptyAllString && !this.IsPostBack ? DefaultValue : value));
        }
        set
        {
            var selected = this.ForeignKeyColumn.ParentTable.GetPrimaryKeyString(value);
            this.DropDownList1.SelectedValue = selected;
            this.NotifySubjectChanged(value);
        }
    }


    protected override void OnDataBinding(EventArgs e)
    {
        //base.OnDataBinding(e);
        //this.OriginalSelectedValueString = GetSelectedValueString();
        var lastSelected = this.GetSelectedValueString();

        PopulateListControl(DropDownList1);

        AssignControlSelectedValue(lastSelected);

        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }


    public override void OnSubjectChanged(object sender, SubjectChangedEventArgs e)
    {
        var lastSelected = this.DropDownList1.SelectedValue;
        this.PopulateListControl(this.DropDownList1);
        AssignControlSelectedValue(lastSelected);

        //if(lastSelected != this.DropDownList1.SelectedValue)
        base.OnSubjectChanged(sender, e);
    }


    protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }
}
