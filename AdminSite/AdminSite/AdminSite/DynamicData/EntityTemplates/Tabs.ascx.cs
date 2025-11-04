using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.CommonLibrary.DataAnnotations;
using IConnectix.CommonLibrary.DynamicData;
using AjaxControlToolkit;

public partial class TabsTemplate : DynamicData.CustomEntityTemplateUserControl 
{
    private MetaColumn currentColumn;

    protected override void OnLoad(EventArgs e)
    {
        this.lnkEdit.Visible = this.Table.IsAllowUpdate();
        foreach (MetaColumn column in Table.GetScaffoldColumns(Mode, ContainerType))
        {
            if (!column.IsScaffoldForCurrentUser()) continue;

            currentColumn = column;
            
            Control item = new _NamingContainer();

            var template = this.currentColumn.GetEntityTemplate();

            var templateControl = ((template != EntityTemplateAttribute.Empty) ? (this.FindControl(template.EntityTemplate) as EntityTemplate) : Detail) ?? Detail;

            templateControl.ItemTemplate.InstantiateIn(item);
            templateControl.Controls.Add(item);

            if (template.EntityTemplate == "List") { 
                Control item2 = new _NamingContainer();
                this.ListHeader.ItemTemplate.InstantiateIn(item2);
                this.ListHeader.Controls.Add(item2);
            }
        }
    }


    protected void Label_Init(object sender, EventArgs e)
    {
        Label label = (Label)sender;
        label.Text = currentColumn.DisplayName;
    }

    protected void DynamicControl_Init(object sender, EventArgs e)
    {
        DynamicControl dynamicControl = (DynamicControl)sender;
        dynamicControl.DataField = currentColumn.Name;
    }

    public class _NamingContainer : Control, INamingContainer { }

    protected void HeaderText_Init(object sender, EventArgs e)
    {
        var s = @"<a href=""#" + currentColumn.Name + @""" aria-controls=""" + currentColumn.Name + @""" role=""tab"" data-toggle=""tab"" >" + currentColumn.DisplayName + @"</a>";
        ((Literal)sender).Text = s;
    }
    protected void ContentStartTag_Init(object sender, EventArgs e)
    {
        var s = @"<div role=""tabpanel"" class=""tab-pane dd-tabContent"" id=""" + currentColumn.Name + @""">";
        ((Literal)sender).Text = s;
    }
}
