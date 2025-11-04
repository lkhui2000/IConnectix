using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;

using DynamicData;

public partial class DynamicData_Default : PageBase
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var visibleTables = Global.MetaModels.SelectMany(x => x.Value.VisibleTables);

        if (visibleTables.Count() == 0)
        {
            throw new InvalidOperationException("There are no accessible tables. Make sure that at least one data model is registered in Global.asax and scaffolding is enabled or implement custom pages.");
        }
        Menu1.DataSource = visibleTables;
        Menu1.DataBind();
        
    }

    private Dictionary<string, string> tableModelDic = new Dictionary<string, string>();


    public string GetModelName(MetaModel model)
    {
        return Global.MetaModels.Where(x => x.Value == model).FirstOrDefault().Key;
    }




    
}