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

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using DynamicData;

using DynamicData.WebControls;
using System.Reflection;
public partial class ManyToManyTreeViewField : System.Web.DynamicData.FieldTemplateUserControl
{

    protected ObjectContext ObjectContext { get; set; }

    public void Page_Load(object sender, EventArgs e)
    {
        this.TreeView1.Enabled = !this.Column.IsReadOnlyControl(this);
        Microsoft.AspNet.EntityDataSource.EntityDataSource ds = (Microsoft.AspNet.EntityDataSource.EntityDataSource)this.FindDataSourceControl();

        ds.ContextCreated += (_, e2) => { ObjectContext = e2.Context; };

        ds.Updating += ds_InsertingOrUpdating;
        ds.Inserting += ds_InsertingOrUpdating;
    }

    void ds_InsertingOrUpdating(object sender, Microsoft.AspNet.EntityDataSource.EntityDataSourceChangingEventArgs e)
    {
        MetaTable childTable = ChildrenColumn.ChildTable;

        if (Mode == DataBoundControlMode.Edit)
        {
            ObjectContext.LoadProperty(e.Entity, Column.Name);
        }

        dynamic entityCollection = Column.EntityTypeProperty.GetValue(e.Entity, null);

        var checkedNodes = this.TreeView1.CheckedNodes.Cast<TreeNode>().ToList();

        // Go through all the territories (not just those for this employee)
        foreach (dynamic childEntity in childTable.GetQuery(e.Context))
        {

            // Check if the employee currently has this territory
            var inList = ListContainsEntity(childTable, entityCollection, childEntity);

            // Find the checkbox for this territory, which gives us the new state
            string pkString = childTable.GetPrimaryKeyString(childEntity);


            var isChecked = checkedNodes.Any(x => x.Value == pkString);


            if ((!isChecked && !inList) || (isChecked && inList))
                continue;

            if (!isChecked && inList)
                entityCollection.Remove(childEntity);

            if (isChecked && !inList)
                entityCollection.Add(childEntity);
        }

    }


    private static bool ListContainsEntity(MetaTable table, IEnumerable<object> list, object entity)
    {
        if (list == null) return false;
        return list.Any(e => AreEntitiesEqual(table, e, entity));
    }

    private static bool AreEntitiesEqual(MetaTable table, object entity1, object entity2)
    {
        return Enumerable.SequenceEqual(table.GetPrimaryKeyValues(entity1), table.GetPrimaryKeyValues(entity2));
    }


    public override Control DataControl
    {
        get
        {
            return TreeView1;
        }
    }

    #region TreeViewFunction

    public TreeViewCheckItem[] Items
    {
        get
        {
            var list = (TreeViewCheckItem[])this.ViewState["Items"];
            return list;
        }
        set
        {
            this.ViewState["Items"] = value;
        }
    }

    private void BindItems(List<TreeViewCheckItem> list)
    {
        var root = new TreeNode();

        list.ForEach((n) =>
        {
            var arr = n.Value.Split('_').ToList();
            var node = root;
            for (int i = 0; i < arr.Count; i++)
            {
                var text = arr[i];
                node = CheckAndGet(node, text);
                if (arr.Count - 1 == i)
                {
                    node.ShowCheckBox = n.Checkable ?? true;
                    node.Value = n.Value;
                    node.Checked = n.Checked ?? false;
                    node.SelectAction = TreeNodeSelectAction.None;
                }
            }
        });

        var type = this.UIHintParam_ManyToManyTreeViewRetrieveLabelType();
        var name = this.UIHintParam_ManyToManyTreeViewRetrieveLabelFunctionName();
        MethodInfo labelMethod = null;
        if (type != null && !string.IsNullOrEmpty(name))
            labelMethod = type.GetMethod(name);

        var nodes = root.ChildNodes;
        foreach (TreeNode t in nodes)
        {
            FillTreeNodeLabel(labelMethod, t);
        }

        this.TreeView1.Nodes.Add(root.ChildNodes[0]);
    }


    public List<TreeViewCheckItem> GetCheckedList()
    {
        var checkeds = this.TreeView1.CheckedNodes
            .Cast<TreeNode>()
            .Where(x=>x.Checked)
            .ToList()
            .ConvertAll(x => new TreeViewCheckItem() { Value = x.Value, Text = x.Text, Checkable = x.ShowCheckBox, Checked = x.Checked });
        return checkeds;
    }

    private static TreeNode CheckAndGet(TreeNode t, string text)
    {
        if (t.Text == text)
            return t;

        foreach (TreeNode c in t.ChildNodes)
        {
            if (c.Text == text)
                return c;
        }
        var n = new TreeNode() { Text = text, ShowCheckBox = false, SelectAction = TreeNodeSelectAction.None };
        t.ChildNodes.Add(n);
        return n;
    }

    private static void FillTreeNodeLabel(MethodInfo method, TreeNode t)
    {
        t.Text = " " + ((method == null) ? t.Text : method.Invoke(null, new object[] { t.Text }) as string);

        if (t.ChildNodes.Count > 0)
            foreach (TreeNode n in t.ChildNodes)
                FillTreeNodeLabel(method, n);
    }


    #endregion

    protected void TreeView1_DataBound(object sender, EventArgs e)
    {
        MetaTable childTable = ChildrenColumn.ChildTable;

        IEnumerable<object> entityCollection = null;

        object entity;
        ICustomTypeDescriptor rowDescriptor = Row as ICustomTypeDescriptor;
        entity = (rowDescriptor != null) ? rowDescriptor.GetPropertyOwner(null) : Row;
        if (entity != null)
            entityCollection = (IEnumerable<object>)Column.EntityTypeProperty.GetValue(entity, null);
        var realEntityCollection = entityCollection as RelatedEnd;

        if (realEntityCollection != null && !realEntityCollection.IsLoaded)
        {
            realEntityCollection.Load();
        }


        var type = this.UIHintParam_ManyToManyTreeViewPopulationConvertType();
        var name = this.UIHintParam_ManyToManyTreeViewPopulationConvertFunctionName();
        MethodInfo convertMethod = null;
        if (type != null && !string.IsNullOrEmpty(name))
            convertMethod = type.GetMethod(name);


        var list = new List<TreeViewCheckItem>();
        foreach (object childEntity in childTable.GetQuery(ObjectContext))
        {
            var isChecked = ListContainsEntity(childTable, entityCollection, childEntity);
            TreeViewCheckItem item;
            if (convertMethod != null)
            {
                item = convertMethod.Invoke(null, new object[] { childEntity, isChecked }) as TreeViewCheckItem;
            }
            else 
            {
                item = new TreeViewCheckItem()
                {
                    Text = childTable.GetDisplayString(childEntity),
                    Value = childTable.GetPrimaryKeyString(childEntity),
                    Checked = ListContainsEntity(childTable, entityCollection, childEntity),
                    Checkable = true
                };    
            }
            list.Add(item);
        }
        this.BindItems(list);
    }




    //private static void FindFillText(TreeNode t, string value, string text)
    //{

    //    if (t.Value == value)
    //        t.Text = text;
    //    else
    //    {
    //        if (t.ChildNodes.Count > 0)
    //            foreach (TreeNode n in t.ChildNodes)
    //                FindFillText(n, value, text);
    //    }
    //}

}

