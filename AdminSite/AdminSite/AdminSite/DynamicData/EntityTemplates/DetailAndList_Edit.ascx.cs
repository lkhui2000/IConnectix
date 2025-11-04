using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.CommonLibrary.DataAnnotations;
using IConnectix.CommonLibrary.DynamicData;

public partial class DetailAndList_EditEntityTemplate : DynamicData.CustomEntityTemplateUserControl //System.Web.DynamicData.EntityTemplateUserControl
{
    private MetaColumn currentColumn;

    protected override void OnLoad(EventArgs e)
    {
        foreach (MetaColumn column in Table.GetScaffoldColumns(Mode, ContainerType))
        {
            if (!column.IsScaffoldForCurrentUser()) continue;

            currentColumn = column;
            
            Control item = new _NamingContainer();

            var template = this.currentColumn.GetEntityTemplate();

            var templateControl = ((template != EntityTemplateAttribute.Empty) ? (this.FindControl(template.EntityTemplate) as EntityTemplate) : Detail) ?? Detail;

            templateControl.ItemTemplate.InstantiateIn(item);
            templateControl.Controls.Add(item);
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

}
