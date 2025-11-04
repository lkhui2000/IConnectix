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
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;
using System.Text.RegularExpressions;
using System.Linq.Expressions;

public partial class ManyToMany_EditField : ObservableFieldTemplateUserControl 
    //System.Web.DynamicData.FieldTemplateUserControl
{

    protected ObjectContext ObjectContext { get; set; }

    public void Page_Load(object sender, EventArgs e)
    {
        // Register for the DataSource's updating event
        //<add tagPrefix="ef" assembly="Microsoft.AspNet.EntityDataSource" namespace="Microsoft.AspNet.EntityDataSource"/>
        CheckBoxList1.Enabled = !this.Column.IsReadOnlyControl(this);
        
        Microsoft.AspNet.EntityDataSource.EntityDataSource ds = (Microsoft.AspNet.EntityDataSource.EntityDataSource)this.FindDataSourceControl();

        ds.ContextCreated += (_, e2) => { ObjectContext = e2.Context; };
        //ds.ContextCreated += (_, ctxCreatedEnventArgs) => ObjectContext = ctxCreatedEnventArgs.Context;

        // This field template is used both for Editing and Inserting
        ds.Updating += DataSource_UpdatingOrInserting2;
        ds.Inserting += DataSource_UpdatingOrInserting2;
    }



    void DataSource_UpdatingOrInserting2(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangingEventArgs e)
    {
        MetaTable childTable = ChildrenColumn.ChildTable;

        // Comments assume employee/territory for illustration, but the code is generic
        if (Mode == DataBoundControlMode.Edit)
        {
            ObjectContext.LoadProperty(e.Entity, Column.Name);
        }

        // Get the collection and make sure it's loaded
        dynamic entityCollection = Column.EntityTypeProperty.GetValue(e.Entity, null);

        // Go through all the territories (not just those for this employee)
        foreach (dynamic childEntity in childTable.GetQuery(e.Context))
        {

            // Check if the employee currently has this territory
            var isCurrentlyInList = ListContainsEntity(childTable, entityCollection, childEntity);

            // Find the checkbox for this territory, which gives us the new state
            string pkString = childTable.GetPrimaryKeyString(childEntity);
            ListItem listItem = CheckBoxList1.Items.FindByValue(pkString);
            if (listItem == null)
                continue;

            // If the states differs, make the appropriate add/remove change
            if (listItem.Selected)
            {
                if (!isCurrentlyInList)
                    entityCollection.Add(childEntity);
            }
            else
            {
                if (isCurrentlyInList)
                    entityCollection.Remove(childEntity);
            }
        }

    }

    private static bool ListContainsEntity(MetaTable table, IEnumerable<object> list, object entity)
    {
        return list.Any(e => AreEntitiesEqual(table, e, entity));
    }

    private static bool AreEntitiesEqual(MetaTable table, object entity1, object entity2)
    {
        return Enumerable.SequenceEqual(table.GetPrimaryKeyValues(entity1), table.GetPrimaryKeyValues(entity2));
    }

    //protected void CheckBoxList1_DataBound(object sender, EventArgs e)
    //{
    //    MetaTable childTable = ChildrenColumn.ChildTable;

    //    // Comments assume employee/territory for illustration, but the code is generic

    //    IEnumerable<object> entityCollection = null;

    //    if (Mode == DataBoundControlMode.Edit)
    //    {
    //        object entity;
    //        ICustomTypeDescriptor rowDescriptor = Row as ICustomTypeDescriptor;
    //        if (rowDescriptor != null)
    //        {
    //            // Get the real entity from the wrapper
    //            entity = rowDescriptor.GetPropertyOwner(null);
    //        }
    //        else
    //        {
    //            entity = Row;
    //        }

    //        // Get the collection of territories for this employee and make sure it's loaded
    //        entityCollection = (IEnumerable<object>)Column.EntityTypeProperty.GetValue(entity, null);
    //        var realEntityCollection = entityCollection as RelatedEnd;
    //        if (realEntityCollection != null && !realEntityCollection.IsLoaded)
    //        {
    //            realEntityCollection.Load();
    //        }
    //    }

    //    // here do filter


    //    // Go through all the territories (not just those for this employee)
    //    foreach (object childEntity in childTable.GetQuery(ObjectContext))
    //    {
    //        // Create a checkbox for it
    //        ListItem listItem = new ListItem(
    //            childTable.GetDisplayString(childEntity),
    //            childTable.GetPrimaryKeyString(childEntity));

    //        // Make it selected if the current employee has that territory
    //        if (Mode == DataBoundControlMode.Edit)
    //        {
    //            listItem.Selected = ListContainsEntity(childTable, entityCollection, childEntity);
    //        }

    //        CheckBoxList1.Items.Add(listItem);
    //    }
    //}



    public override Control DataControl
    {
        get
        {
            return CheckBoxList1;
        }
    }




    public override object SubjectValue
    {
        get
        {
            return this.GetSelectedValues();
        }
        set
        {

            
        }
    }


    protected void CheckBoxList1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!this.SubjectChangedAssigned()) return;
        this.NotifySubjectChanged(this.SubjectValue);
    }


    public object[] GetSelectedValues()
    {


        var selectedList = new List<string>();

        foreach (ListItem item in this.CheckBoxList1.Items)
        {
            if (item.Selected)
                selectedList.Add(item.Value);
        }


        return this.GetSelectedObjects(selectedList);
    }



    private object[] GetSelectedObjects(List<string> selecteds)
    {
        var table = ChildrenColumn.ChildTable;
        var q = table.GetQuery(ObjectContext);

        var columns = table.PrimaryKeyColumns;

        var param = Expression.Parameter(table.EntityType, "row");

        BinaryExpression body = Expression.Equal(Expression.Constant(2), Expression.Constant(1));
        selecteds.ForEach(keyValues =>
        {
            var equals = columns
                .Zip(keyValues.Split(','), (c, x) => new Tuple<MetaColumn, string>(c, x))
                .Where(x=>!string.IsNullOrEmpty(x.Item2))
                .ToList()
                .ConvertAll(x=>{
                    var property = Expression.Property(param, x.Item1.EntityTypeProperty);
                    var converter = TypeDescriptor.GetConverter(property.Type);
                    var constant = Expression.Constant(converter.ConvertTo(x.Item2, property.Type), property.Type);
                    var equal = Expression.Equal(property, constant);
                    return equal;
                });
            Expression ee;
            
            if (equals.Count > 1) {

                ee = equals.FirstOrDefault();
                equals.Skip(1).ToList().ForEach(x => ee = Expression.AndAlso(ee, x));
            }
            else{
                ee = equals.FirstOrDefault();
            }
            body = Expression.OrElse(body, ee);
        });

 

        var whereLambda = Expression.Lambda(body, param);

        var wherCall = Expression.Call(typeof(Queryable), "Where", new Type[] { q.ElementType }, q.Expression, Expression.Quote(whereLambda));

        return q.Provider.CreateQuery<object>(wherCall).ToArray();
    }


    protected void CheckBoxList1_DataBound(object sender, EventArgs e)
    {
        MetaTable childTable = ChildrenColumn.ChildTable;
        IEnumerable<object> entityCollection = null;

        if (Mode == DataBoundControlMode.Edit)
        {
            object entity;
            ICustomTypeDescriptor rowDescriptor = Row as ICustomTypeDescriptor;
            if (rowDescriptor != null)
            {
                entity = rowDescriptor.GetPropertyOwner(null);
            }
            else
            {
                entity = Row;
            }

            entityCollection = (IEnumerable<object>)Column.EntityTypeProperty.GetValue(entity, null);
            var realEntityCollection = entityCollection as RelatedEnd;
            if (realEntityCollection != null && !realEntityCollection.IsLoaded)
            {
                realEntityCollection.Load();
            }
        }

        foreach (object childEntity in ManyToManyPopulation(childTable.GetQuery(ObjectContext), entityCollection))
        {
            ListItem listItem = new ListItem(
                childTable.GetDisplayString(childEntity),
                childTable.GetPrimaryKeyString(childEntity));

            if (Mode == DataBoundControlMode.Edit)
            {
                listItem.Selected = ListContainsEntity(childTable, entityCollection, childEntity);
            }

            CheckBoxList1.Items.Add(listItem);
        }
    }

    private IQueryable ManyToManyPopulation(IQueryable q, IEnumerable<object> list)
    {
        var type = this.UIHintParam_ManyToManyPopulationType();
        var fname = this.UIHintParam_ManyToManyPopulationFunctionName();

        if (type == null && string.IsNullOrEmpty(fname)) return q;

        var method = type.GetMethod(fname);

        return method.Invoke(null, new object[] { q , list, this.ObserveSubjects }) as IQueryable;
    }


    private static object ForeignKeyPopulationFilter(ObservableFieldTemplateUserControl control, MetaForeignKeyColumn column, object records, string orginalSelectedValue)
    {
        var entity = string.IsNullOrEmpty(orginalSelectedValue) ? null : control.GetForeignObject(column, orginalSelectedValue);
        var type = control.UIHintParam_ForeignKeyPopulationFilterType();
        var fname = control.UIHintParam_ForeignKeyPopulationFilterFunctionName();

        if (type == null && string.IsNullOrEmpty(fname)) return records;

        var method = type.GetMethod(fname);

        return method.Invoke(null, new object[] { records, entity, control.ObserveSubjects});
    }


}
