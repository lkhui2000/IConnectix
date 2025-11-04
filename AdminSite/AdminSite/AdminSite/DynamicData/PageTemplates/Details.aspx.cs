using DynamicData;
using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web.Routing;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.Expressions;
using IConnectix.CommonLibrary.DynamicData;
using DataModels;


public partial class Details : PageBase
{

    [Import(typeof(IDynamicDataErrorLogger), AllowDefault = true)]
    public IDynamicDataErrorLogger ErrorLogger { get; set; }


    [Import(typeof(IDynamicDataUserActionTracer), AllowDefault = true)]
    public IDynamicDataUserActionTracer UserActionTracer { get; set; }



    protected MetaTable table;

    protected void Page_Init(object sender, EventArgs e)
    {
        table = DynamicDataRouteHandler.GetRequestMetaTable(Context);
        FormView1.SetMetaTable(table);
        DetailsDataSource.EntityTypeFilter = table.EntityType.Name;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        Title = table.DisplayName;
        DetailsDataSource.Include = table.ForeignKeyColumnsNames;

        this.lnkDelete.Visible = table.IsAllowDelete();
        this.lnkEdit.Visible = table.IsAllowUpdate();
        this.lnkList.Visible = table.ShowListPage();
    }

    protected void FormView1_ItemDeleted(object sender, FormViewDeletedEventArgs e)
    {
        if (e.Exception == null || e.ExceptionHandled)
        {
            this.Page.MessageSuccess(Resources.CommonMessageResource.DeleteSuccess, "ClosePage");
        }
        else {

            if (this.ErrorLogger != null)
                this.ErrorLogger.LogError(e.Exception, "Delete Error Occur", table.Name, this.FormView1.GetDataKeys());

            e.ExceptionHandled = true;

            var ve = e.Exception as ValidationException;
            if (ve != null)
            {
                this.DetailsViewValidator.ErrorMessage = ve.ValidationResult.ErrorMessage;
                this.DetailsViewValidator.IsValid = false;
                return;
            }

            e.Exception.LogIt("Delete Error Occur", refTableName: table.Name, refID: (e.Keys.Count == 1 ? e.Keys[0] : e.Keys.GetDataKeys()));
            this.MessageFail(Resources.CommonMessageResource.DeleteFailed);


        }
    }

    protected void FormView1_DataBound(object sender, EventArgs e)
    {
        try
        {
            this.lnkEdit.NavigateUrl = table.GetActionPath(PageAction.Edit, this.FormView1.DataItem);
            this.litTitle.Text = table.GetDisplayString((this.FormView1.DataItem as ICustomTypeDescriptor).GetPropertyOwner(null));
            this.Page.Title = String.Format("{0} - {1} {2}", table.DisplayName, this.GetLocalResourceObject("litSubHeaderResource.Text"), this.litTitle.Text);

            
            this.UserActionTracer.Trace(string.Format(@"Accessing Details Page - ""{0}""", Title), table.GetPrimaryKeyString(this.FormView1.DataItem));
        }
        catch { 
        }
    }


    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        FormView1.DeleteItem();
    }


    protected void DetailsDataSource_Deleted(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangedEventArgs e)
    {
        var a = e.Entity as IEntityDeletable;
        if (a != null) a.Deleted(sender, new EntityChangedEventArg(this.Page, e));

        this.UserActionTracer.Trace(string.Format(@"Deleted on Details Page - ""{0}""", Title), table.GetPrimaryKeyString(e.Entity));
    }
    protected void DetailsDataSource_Deleting(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangingEventArgs e)
    {
        var a = e.Entity as IEntityDeletable;
        if (a != null) a.Deleting(sender, new EntityChangingEventArg(this.Page, e));

    }
}
