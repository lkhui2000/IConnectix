using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel;
//using System.Data.Objects.DataClasses;
using System.Data.Entity.Core.Objects.DataClasses;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using System.Web.Routing;
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;

public partial class ListChildrenField : NavigatableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{

    private string _navigateUrl;

    public string NavigateUrl
    {
        get
        {
            return _navigateUrl;
        }
        set
        {
            _navigateUrl = value;
        }
    }




    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected override void OnDataBinding(EventArgs e)
    {
        base.OnDataBinding(e);

        object entity;
        ICustomTypeDescriptor rowDescriptor = Row as ICustomTypeDescriptor;
        if (rowDescriptor != null)
        {
            // Get the real entity from the wrapper
            entity = rowDescriptor.GetPropertyOwner(null);
        }
        else
        {
            entity = Row;
        }
        // Get the collection and make sure it's loaded
        var entityCollection = Column.EntityTypeProperty.GetValue(entity, null);
        var realEntityCollection = entityCollection as RelatedEnd;
        if (realEntityCollection != null && !realEntityCollection.IsLoaded)
        {
            realEntityCollection.Load();
        }

        // Bind the repeater to the list of children entities
        DataList1.DataSource = entityCollection;
        DataList1.DataBind();

        RenderInsertLink(entity);

    }

    public void RenderInsertLink(object entity)
    {
        var rd = new RouteValueDictionary();

        var column = this.ChildrenColumn.ChildTable.Columns.OfType<MetaForeignKeyColumn>().Where(x => x.ParentTable == Table).FirstOrDefault();
        if (column == null) return;

        var values = Table.GetPrimaryKeyValues(entity);
        values.Zip(column.ForeignKeyNames.ToList(), (x, y) => { return new KeyValuePair<string, object>(y, x); }).ToList().ForEach(x => rd.Add(x.Key, x.Value));

        this.lnkInsert.NavigateUrl = this.ChildrenColumn.ChildTable.GetActionPath(PageAction.Insert, rd);
    }

    public NavigationTarget InsertNavigation
    {
        get {
            return NavigationTarget.Overlay;
        }
    }

    public string GetDisplayName(object o)
    {
        return this.Column.Table.GetDisplayString(o);
    }







    public override Control DataControl
    {
        get
        {
            return this.DataList1;
        }
    }

}
