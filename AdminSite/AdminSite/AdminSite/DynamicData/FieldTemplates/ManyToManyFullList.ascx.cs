using System;
using System.Data;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Collections;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using System.Web.DynamicData;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Core.Objects.DataClasses;

using IConnectix.CommonLibrary.Extensions;

public partial class ManyToManyFullListField : System.Web.DynamicData.FieldTemplateUserControl
{

    protected ObjectContext ObjectContext { get; set; }

    public void Page_Load(object sender, EventArgs e)
    {
        // Register for the DataSource's updating event
        //<add tagPrefix="ef" assembly="Microsoft.AspNet.EntityDataSource" namespace="Microsoft.AspNet.EntityDataSource"/>

        Microsoft.AspNet.EntityDataSource.EntityDataSource ds = (Microsoft.AspNet.EntityDataSource.EntityDataSource)this.FindDataSourceControl();

        ds.ContextCreated += (_, e2) => { ObjectContext = e2.Context; };

    }





    private static bool ListContainsEntity(MetaTable table, IEnumerable<object> list, object entity)
    {
        return list.Any(e => AreEntitiesEqual(table, e, entity));
    }

    private static bool AreEntitiesEqual(MetaTable table, object entity1, object entity2)
    {
        return Enumerable.SequenceEqual(table.GetPrimaryKeyValues(entity1), table.GetPrimaryKeyValues(entity2));
    }

    protected void CheckBoxList1_DataBound(object sender, EventArgs e)
    {
        MetaTable childTable = ChildrenColumn.ChildTable;

        // Comments assume employee/territory for illustration, but the code is generic

        IEnumerable<object> entityCollection = null;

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

        // Get the collection of territories for this employee and make sure it's loaded
        entityCollection = (IEnumerable<object>)Column.EntityTypeProperty.GetValue(entity, null);
        var realEntityCollection = entityCollection as RelatedEnd;
        if (realEntityCollection != null && !realEntityCollection.IsLoaded)
        {
            realEntityCollection.Load();
        }

        // Go through all the territories (not just those for this employee)
        foreach (object childEntity in childTable.GetQuery(ObjectContext))
        {
            // Create a checkbox for it
            ListItem listItem = new ListItem(
                childTable.GetDisplayString(childEntity),
                childTable.GetPrimaryKeyString(childEntity));

            listItem.Selected = ListContainsEntity(childTable, entityCollection, childEntity);

            CheckBoxList1.Items.Add(listItem);
        }
    }



    public override Control DataControl
    {
        get
        {
            return CheckBoxList1;
        }
    }

}
