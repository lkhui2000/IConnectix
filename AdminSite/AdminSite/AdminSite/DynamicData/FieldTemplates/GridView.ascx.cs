using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
using System.Data.Entity.Core.Objects.DataClasses;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using IConnectix.CommonLibrary.DynamicData;
using System.Web.Routing;
using System.Text.RegularExpressions;

using System.Web.UI.WebControls.Expressions;
using DynamicData.WebControls;
using DynamicData;
using System.ComponentModel.Composition;
using DataModels;
//using IConnectix.CommonLibrary.DynamicData.WebControls;


public partial class GridViewField : NavigatableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{

    [Import(typeof(IDynamicDataErrorLogger), AllowDefault = true)]
    public IDynamicDataErrorLogger ErrorLogger { get; set; }


    public MetaTable childTable;


    protected override void OnInit(EventArgs e)
    {
        //DependencyComposer.Compose(this);
        base.OnInit(e);
    }

    protected void Page_Init(object sender, EventArgs e)
    {
        childTable = this.ChildrenColumn.ChildTable;
        SetupDatasource();
        SetupFieldFilterRepeater();
    }

    public void SetupFieldFilterRepeater()
    {
        this.FieldFilterRepeater.Table = this.childTable;
        this.FieldFilterRepeater.FiltersString = this.UIHintParam_GridViewFilters();

        var column = childTable.Columns.OfType<MetaForeignKeyColumn>().Where(x => x.ParentTable == this.Table).FirstOrDefault();
        //this.FieldFilterRepeater.ForeignKeysString = string.Join(",", column.ForeignKeyNames.ToList());
        this.FieldFilterRepeater.ForeignKeyColumn = column;

        this.FieldFilterRepeater.Initialize();

        

        FieldFilters.Visible = !string.IsNullOrEmpty(this.FieldFilterRepeater.FiltersString) && (ContainerType == ContainerType.Item);
    }


    public void SetupDatasource()
    {
        this.GridView1.SetMetaTable(childTable);
        //this.GridView1.SetMetaTable(childTable, childTable.GetColumnValuesFromRoute(Context));
        GridDataSource.EntityTypeFilter = childTable.EntityType.Name;
        GridDataSource.ContextTypeName = childTable.DataContextType.FullName;
        GridDataSource.EntitySetName = childTable.DataContextPropertyName;
        GridDataSource.Include = childTable.ForeignKeyColumnsNames;

        var primaryKeys = childTable.PrimaryKeyColumns.ToList().ConvertAll(z => z.Name).ToArray();

        this.GridView1.DataKeyNames = primaryKeys;
        var displayColumns = this.UIHintParam_GridViewDisplayColumns();
        if (!String.IsNullOrEmpty(displayColumns))
            this.GridView1.ColumnsGenerator = new MyAutoFieldGenerator(childTable, this.UIHintParam_GridViewDisplayColumns());
        
    }

    public void SetupQueryExtender()
    {
        var exp = new PropertyExpression();

        var values = this.Table.GetPrimaryKeyValues(this.Row);
        var columns = this.childTable.Columns.OfType<MetaForeignKeyColumn>().Where(x => x.ParentTable == Table).FirstOrDefault();

        values.Zip(columns.ForeignKeyNames.ToList(), (x, y) =>
        {
            return new KeyValuePair<string, object>(y, x);
        }).ToList().ForEach(x => exp.Parameters.Add(x.Key, x.Value.ToString()));

        GridQueryExtender.Expressions.Add(exp);

        if (childTable.SortColumn != null)
            GridQueryExtender.Expressions.Add(new OrderByExpression()
            {
                DataField = childTable.SortColumn.Name,
                Direction = childTable.SortDescending ? SortDirection.Descending : SortDirection.Ascending
            });


        //////////////////////////////////////////////////////////////////////////////////////////
        
        var filterType = this.UIHintParam_GridViewPopulationFilterType();
        var filterFunctionName = this.UIHintParam_GridViewPopulationFilterFunctionName();
        if (filterType != null && !string.IsNullOrEmpty(filterFunctionName))
        {
            var ee = new MethodExpression() { MethodName = filterFunctionName, TypeName = filterType.FullName };
            this.GridQueryExtender.Expressions.Add(ee);
        }

    }


    public string GetDetailTargetString()
    {
        return String.Format("overlay~{{rel:'{0}', onClosed:RefreshQueryableDataSource}}", childTable.Name);
    }
    


    protected void Page_Load(object sender, EventArgs e)
    {
        this.lnkInsert.Text = Resources.CommonControlKeywordResource.AddNew;
        this.lnkList.Text = Resources.CommonControlKeywordResource.View + ChildrenColumn.ChildTable.DisplayName;
        this.GridView1.Columns[0].Visible = this.UIHintParam_GridViewShowActionColumns();
    }

    
    protected override void OnDataBinding(EventArgs e)
    {
        if (ContainerType == ContainerType.Item)
        {
            SetupQueryExtender();
            //this.FieldFilterRepeater.Set
            this.FieldFilterRepeater.SetForeignKeyValue(this.Table.GetPrimaryKeyString(this.Row));
            RenderInsertLink();
        }
        else {
            this.GridView1.Visible = false;
            this.GridView1.DataSourceID = null;
        }
        base.OnDataBinding(e);
    }

    public void RenderInsertLink()
    {
        var rd = new RouteValueDictionary();

        var column = this.ChildrenColumn.ChildTable.Columns.OfType<MetaForeignKeyColumn>().Where(x => x.ParentTable == Table).FirstOrDefault();
        if (column == null) return;

        var values = Table.GetPrimaryKeyValues(this.Row);
        values.Zip(column.ForeignKeyNames.ToList(), (x, y) => { return new KeyValuePair<string, object>(y, x); }).ToList().ForEach(x => rd.Add(x.Key, x.Value));

        this.lnkInsert.NavigateUrl = this.ChildrenColumn.ChildTable.GetActionPath(PageAction.Insert, rd);
    }

    public string GetDisplayName(object o)
    {
        return this.Column.Table.GetDisplayString(o);
    }

    public override Control DataControl
    {
        get
        {
            if (ContainerType == ContainerType.Item)
                return this.GridView1;
            else
                return this.lnkList;
        }
    }

    protected string GetChildrenPath()
    {
        if (!AllowNavigation)
        {
            return null;
        }


        return ChildrenPath;
    }

    public string DisplayPageSizes()
    {
        return this.UIHintParam_GridViewPageSizes();
    }


    protected class MyAutoFieldGenerator : IAutoFieldGenerator
    {
        protected MetaTable table;
        protected string[] displayColumns;
        public MyAutoFieldGenerator(MetaTable table, string displayColumns)
        {
            this.table = table;

            var s = new Regex(@"\s*,\s*");
            this.displayColumns = s.Split(displayColumns ?? "");
        }
        public System.Collections.ICollection GenerateFields(Control control)
        {
            List<DynamicField> oFields = new List<DynamicField>();

            if (this.displayColumns.Count() == 0)
            {
                foreach (MetaColumn column in table.Columns)
                {
                    if (!column.Scaffold)
                        continue;

                    DynamicField newField = new DynamicField();
                    newField.DataField = column.Name;
                    oFields.Add(newField);
                }
                goto ReturnFields;
            }

            this.displayColumns.ToList().ForEach(x =>
            {
                if (!table.Columns.Any(c => c.Name == x)) return;

                DynamicField newField = new DynamicField();
                newField.DataField = x;
                oFields.Add(newField);
            });


            ReturnFields:

            return oFields;
        }
    }


    protected void FilterLabel_PreRender(object sender, EventArgs e)
    {
        Label label = (Label)sender;
        FieldDynamicFilter dynamicFilter = (FieldDynamicFilter)label.FindControl("FieldDynamicFilter");
        var  fuc = dynamicFilter.FilterTemplate as QueryableFilterUserControl;
        if (fuc != null && fuc.FilterControl != null)
        {
            label.AssociatedControlID = fuc.FilterControl.GetUniqueIDRelativeTo(label);
        }
    }

    protected void FieldDynamicFilter_FilterChanged(object sender, EventArgs e)
    {
        GridView1.PageIndex = 0;
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ((IQueryableDataSource)this.GridDataSource).RaiseViewChanged();
    }
    protected void GridView1_RowDeleted(object sender, GridViewDeletedEventArgs e)
    {
        if (e.Exception == null)
        {
            this.Page.MessageSuccess(Resources.CommonMessageResource.DeleteSuccess);
        }
        else
        {
            
            if (this.ErrorLogger != null)
                this.ErrorLogger.LogError(e.Exception, "Delete Error Occur.", childTable.Name, refID: (e.Keys.Count == 1 ? e.Keys[0] : e.Keys.GetDataKeys()));

            e.ExceptionHandled = true;

            var ve = e.Exception as ValidationException;
            if (ve != null)
            {
                this.GridViewValidator.ErrorMessage = ve.ValidationResult.ErrorMessage;
                this.GridViewValidator.IsValid = false;
                return;
            }

            e.Exception.LogIt("Delete Error Occur", refTableName: childTable.Name, refID: (e.Keys.Count == 1 ? e.Keys[0] : e.Keys.GetDataKeys()));
            this.Page.MessageFail(Resources.CommonMessageResource.DeleteFailed);

        }
    }

    protected void GridDataSource_Deleted(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangedEventArgs e)
    {
        var a = e.Entity as IEntityDeletable;
        if (a != null) a.Deleted(sender, new EntityChangedEventArg(this.Page, e));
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

        Highligh hl = childTable.Highligthing(o);
        e.Row.CssClass = "dd-gridview-row " + hl.GetHighlighCssClass();

    }
}
