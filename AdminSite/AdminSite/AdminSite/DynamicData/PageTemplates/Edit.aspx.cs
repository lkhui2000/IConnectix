using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Validation;
using System.Web;
using System.Web.DynamicData;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.Expressions;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using System.Threading;
using DynamicData;
using System.ComponentModel.Composition;

using IConnectix.CommonLibrary.DynamicData;
using DataModels;
using System.Data.Entity.Core;
using System.Data.Entity;
using System.Collections.Specialized;





public partial class Edit : PageBase
{
    [Import(typeof(IDynamicDataErrorLogger), AllowDefault = true)]
    public IDynamicDataErrorLogger ErrorLogger { get; set; }


    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }


    protected MetaTable table;

    private bool itemUpdated = false;

    protected void Page_Init(object sender, EventArgs e)
    {
        table = DynamicDataRouteHandler.GetRequestMetaTable(Context);
        FormView1.SetMetaTable(table);
        //DataModels.GameCenterModel.GameCenterDataContext
        DetailsDataSource.EntityTypeFilter = table.EntityType.Name;
        DetailsDataSource.Include = table.ForeignKeyColumnsNames;
    }

    protected void Page_Load(object sender, EventArgs e)
    {

        Title = table.DisplayName;
        //DetailsDataSource.Include = table.ForeignKeyColumnsNames;

        this.lnkList.Visible = table.ShowListPage();
    }

    protected void FormView1_ItemCommand(object sender, FormViewCommandEventArgs e)
    {
        if (e.CommandName == DataControlCommands.CancelCommandName)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Edit.Cancel.ClosePage", "ClosePage();", true);
        }
    }

    protected void FormView1_DataBound(object sender, EventArgs e)
    {
        try
        {
            this.lnkDetails.NavigateUrl = table.GetActionPath(PageAction.Details, this.FormView1.DataItem);
            this.litTitle.Text = table.GetDisplayString((this.FormView1.DataItem as ICustomTypeDescriptor).GetPropertyOwner(null));
            this.Page.Title = String.Format("{0} - {1} {2} ", table.DisplayName, this.GetLocalResourceObject("litSubHeaderResource.Text"), this.litTitle.Text);

            if (!itemUpdated)
                this.UserActionTracer.Trace(string.Format(@"Accessing Edit Page - ""{0}""", Title), table.GetPrimaryKeyString(this.FormView1.DataItem));
            else
                this.UserActionTracer.Trace(string.Format(@"Updated on Edit Page - ""{0}""", Title), table.GetPrimaryKeyString(this.FormView1.DataItem));
        }
        catch { 
        }
    }

    


    protected void FormView1_ItemUpdated(object sender, FormViewUpdatedEventArgs e)
    {
        if (e.Exception == null || e.ExceptionHandled)
        {
            this.Page.MessageSuccess(Resources.CommonMessageResource.UpdateComplete, "ClosePage");
        }
        else
        {
            e.KeepInEditMode = true;

            if (e.Exception is ValidationException || e.Exception is AggregateException) return;

            if (this.ErrorLogger != null)
                this.ErrorLogger.LogError(e.Exception, "Update Error Occur", table.Name, this.FormView1.GetDataKeys());

            this.MessageFail(Resources.CommonMessageResource.UpdateFailed);
        }
    }


    protected void DetailsDataSource_Updating(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangingEventArgs e)
    {
        table.FillUpNavigationProperties(e.Context, e.Entity);

        var a = e.Entity as IEntityUpdatable;
        if (a != null) a.Updating(sender, new EntityChangingEventArg(this, e));
    }
    protected void DetailsDataSource_Updated(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangedEventArgs e)
    {
        var a = e.Entity as IEntityUpdatable;
        if (a != null) a.Updated(sender, new EntityChangedEventArg(this, e));

        this.itemUpdated = true;   
    }
}
