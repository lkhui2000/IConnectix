using DynamicData.RouteHandlers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;
using DynamicData;
using System.ComponentModel.Composition;

public partial class DynamicData_Tables : PageBase
{

    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }


    public MetaModel model;


    protected void Page_Load(object sender, EventArgs e)
    {
        model = MetaModelsRouteHandler.GetModel(Context);
        this.litHeadTitle.Text = model.GetDisplayName();

        if (model.VisibleTables.Count() == 0)
        {
            throw new InvalidOperationException("There are no accessible tables. Make sure that at least one data model is registered in Global.asax and scaffolding is enabled or implement custom pages.");
        }
        Menu1.DataSource = model.VisibleTables;
        Menu1.DataBind();

        this.UserActionTracer.Trace(string.Format(@"Accessing Model Page - ""{0}""", this.litHeadTitle.Text));
    }
}