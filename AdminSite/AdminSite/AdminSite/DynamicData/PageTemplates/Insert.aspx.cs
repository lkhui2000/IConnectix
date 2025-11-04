using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Validation;
using System.Web.DynamicData;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.Expressions;


using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.Composition;
using DynamicData;
using IConnectix.CommonLibrary.DynamicData;
using System.Data.Entity.Core.Objects.DataClasses;
using DataModels;



public partial class Insert : PageBase
{
    [Import(typeof(IDynamicDataErrorLogger), AllowDefault = true)]
    public IDynamicDataErrorLogger ErrorLogger { get; set; }


    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }



    protected MetaTable table;

    protected void Page_Init(object sender, EventArgs e)
    {
        table = DynamicDataRouteHandler.GetRequestMetaTable(Context);
        FormView1.SetMetaTable(table, table.GetColumnValuesFromRoute(Context));
        DetailsDataSource.EntityTypeFilter = table.EntityType.Name;
        //DetailsDataSource.Include = table.ForeignKeyColumnsNames;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Title = string.Format("{0} - {1}", table.DisplayName, this.GetLocalResourceObject("litSubHeaderResource.Text"));
        
        this.lnkList.Visible = table.ShowListPage();

        if (!this.Page.IsPostBack)
            this.UserActionTracer.Trace(string.Format(@"Accessing Insert Page - ""{0}""", Title));
    }

    protected void FormView1_ItemCommand(object sender, FormViewCommandEventArgs e)
    {   
        if (e.CommandName == DataControlCommands.CancelCommandName)
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Insert.Cancel.ClosePage", "ClosePage();", true);
        }
    }

    protected void FormView1_ItemInserted(object sender, FormViewInsertedEventArgs e)
    {
        if (e.Exception == null || e.ExceptionHandled)
        {
            this.MessageSuccess(Resources.CommonMessageResource.InsertSuccess, "ClosePage");
        }
        else
        {
            e.KeepInInsertMode = true;

            if (e.Exception is ValidationException || e.Exception is AggregateException) return;

            if (this.ErrorLogger != null)
                this.ErrorLogger.LogError(e.Exception, "Insert Error Occur.", table.Name);

            e.ExceptionHandled = true;
            this.MessageFail(Resources.CommonMessageResource.InsertFailed);
        }
    }


    protected void DetailsDataSource_Inserting(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangingEventArgs e)
    {
        table.FillUpNavigationProperties(e.Context, e.Entity);

        var a = e.Entity as IEntityInsertable;
        if (a != null)
            a.Inserting(sender, new EntityChangingEventArg(this.Page, e));
    }
    protected void DetailsDataSource_Inserted(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangedEventArgs e)
    {
        var a = e.Entity as IEntityInsertable;
        if (a != null)
            a.Inserted(sender, new EntityChangedEventArg(this.Page, e));

        this.UserActionTracer.Trace(string.Format(@"Inserted on Insert Page - ""{0}""", Title), table.GetPrimaryKeyString(e.Entity));
    }
}
