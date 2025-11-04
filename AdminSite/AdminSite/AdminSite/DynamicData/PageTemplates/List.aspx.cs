using DynamicData.WebControls;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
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
using DataModels;
using IConnectix.CommonLibrary.DataAnnotations;



public partial class List : PageBase
{
    [Import(typeof(IDynamicDataErrorLogger), AllowDefault = true)]
    public IDynamicDataErrorLogger ErrorLogger { get; set; }


    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }



    protected MetaTable table;

    protected void Page_Init(object sender, EventArgs e)
    {
        table = DynamicDataRouteHandler.GetRequestMetaTable(Context);
        var dic = table.GetColumnValuesFromRoute(Context);
        GridView1.SetMetaTable(table, dic);
        GridDataSource.EntityTypeFilter = table.EntityType.Name;        

        if (table.SortColumn != null)
            GridQueryExtender.Expressions.Add(new OrderByExpression()
            {
                DataField = table.SortColumn.Name,
                Direction = table.SortDescending ? SortDirection.Descending : SortDirection.Ascending
            });
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Title = table.DisplayName;
        GridDataSource.Include = table.ForeignKeyColumnsNames;

        // Disable various options if the table is readonly
        if (table.IsReadOnly)
            GridView1.Columns[0].Visible = false;

        this.lnkInsert.Visible = table.IsAllowInsert();
        btnFiltersToggle.Visible = Filters.Visible = table.GetFilteredColumns().Count() > 0;

        if (!this.Page.IsPostBack)
            this.UserActionTracer.Trace(string.Format(@"Accessing List Page - ""{0}""", Title));
    }

    protected void Label_PreRender(object sender, EventArgs e)
    {
        Label label = (Label)sender;
        DynamicFilter dynamicFilter = (DynamicFilter)label.FindControl("DynamicFilter");
        QueryableFilterUserControl fuc = dynamicFilter.FilterTemplate as QueryableFilterUserControl;
        if (fuc != null && fuc.FilterControl != null)
        {
            label.AssociatedControlID = fuc.FilterControl.GetUniqueIDRelativeTo(label);
        }
    }

    protected override void OnPreRenderComplete(EventArgs e)
    {
        //RouteValueDictionary routeValues = new RouteValueDictionary(GridView1.GetDefaultValues());
        //this.lnkInsert.NavigateUrl = table.GetActionPath(PageAction.Insert, routeValues);
        base.OnPreRenderComplete(e);
    }

    protected void DynamicFilter_FilterChanged(object sender, EventArgs e)
    {
        GridView1.PageIndex = 0;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ((IQueryableDataSource)this.GridDataSource).RaiseViewChanged();
    }


    public string GetItemDisplayString(object dataItem)
    {
        var o = (dataItem as ICustomTypeDescriptor);
        return (o == null) ? "" : table.GetDisplayString(o.GetPropertyOwner(null));
    }

    protected void GridView1_RowDeleted(object sender, GridViewDeletedEventArgs e)
    {
        if (e.Exception == null)
        {
            this.MessageSuccess(Resources.CommonMessageResource.DeleteSuccess);
        }
        else
        {
            if (this.ErrorLogger != null)
                this.ErrorLogger.LogError(e.Exception, "Delete Error Occur.", table.Name, refID: (e.Keys.Count == 1 ? e.Keys[0] : e.Keys.GetDataKeys()));

            e.ExceptionHandled = true;

            var ve = e.Exception as ValidationException;
            if (ve != null)
            {
                this.GridViewValidator.ErrorMessage = ve.ValidationResult.ErrorMessage;
                this.GridViewValidator.IsValid = false;
                return;
            }

            e.Exception.LogIt("Delete Error Occur", refTableName: table.Name, refID: (e.Keys.Count == 1 ? e.Keys[0] : e.Keys.GetDataKeys()));
            this.MessageFail(Resources.CommonMessageResource.DeleteFailed);

            //var message = this.FormatExceptionMessage(e.Exception) ?? Resources.CommonMessageResource.DeleteFailed;
            //this.MessageFail(message);

        }
    }


    protected void GridDataSource_Deleted(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangedEventArgs e)
    {
        var a = e.Entity as IEntityDeletable;
        if (a != null) a.Deleted(sender, new EntityChangedEventArg(this.Page, e));

        this.UserActionTracer.Trace(string.Format(@"Deleted on List Page - ""{0}""", Title), table.GetPrimaryKeyString(e.Entity));
    }
    protected void GridDataSource_Deleting(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangingEventArgs e)
    {
        var a = e.Entity as IEntityDeletable;
        if (a != null) a.Deleting(sender, new EntityChangingEventArg(this.Page, e));
    }
    protected void GridView1_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.DataItem == null) return;

        var o = (e.Row.DataItem as ICustomTypeDescriptor).GetPropertyOwner(null);

        Highligh hl = table.Highligthing(o);
        e.Row.CssClass = "dd-gridview-row " + hl.GetHighlighCssClass();
    }


}
