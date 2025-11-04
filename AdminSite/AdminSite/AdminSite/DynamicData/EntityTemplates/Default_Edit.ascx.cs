using IConnectix.CommonLibrary.DataAnnotations;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;
using DynamicData;
using System.ComponentModel.Composition;

using IConnectix.CommonLibrary.DynamicData;





public partial class Default_EditEntityTemplate : DynamicData.CustomEntityTemplateUserControl
{
    private MetaColumn currentColumn;

    protected override void OnLoad(EventArgs e)
    {
        foreach (MetaColumn column in Table.GetScaffoldColumns(Mode, ContainerType))
        {
            if (!column.IsScaffoldForCurrentUser()) continue;

            currentColumn = column;
            Control item = new DefaultEntityTemplate._NamingContainer();
            EntityTemplate1.ItemTemplate.InstantiateIn(item);
            EntityTemplate1.Controls.Add(item);
        }
    }

    protected void Label_Init(object sender, EventArgs e)
    {
        Label label = (Label)sender;
        label.Text = currentColumn.DisplayName;
    }

    protected void Label_PreRender(object sender, EventArgs e)
    {
        Label label = (Label)sender;
        DynamicControl dynamicControl = (DynamicControl)label.FindControl("DynamicControl");
        FieldTemplateUserControl ftuc = dynamicControl.FieldTemplate as FieldTemplateUserControl;
        if (ftuc != null && ftuc.DataControl != null)
        {
            label.AssociatedControlID = ftuc.DataControl.GetUniqueIDRelativeTo(label);
        }
    }

    protected void DynamicControl_Init(object sender, EventArgs e)
    {
        DynamicControl dynamicControl = (DynamicControl)sender;
        dynamicControl.DataField = currentColumn.Name;
        //dynamicControl.Mode = DataBoundControlMode.Edit;

        //if (!currentColumn.Attributes.IsAllowUpdate()) {
        //dynamicControl.Mode = DataBoundControlMode.ReadOnly;
        //}

        //var editableFor = currentColumn.Attributes.OfType<EditableForAttribute>().FirstOrDefault();
        //if (this.EditableChecker != null && editableFor != null)
        //{
        //    var editable = this.EditableChecker.IsUserinRoles(editableFor.Roles);
        //    if (!editable)
        //        dynamicControl.Mode = DataBoundControlMode.ReadOnly;
        //}

    }


}
