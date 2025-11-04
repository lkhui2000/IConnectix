using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;

public partial class RolesTreeViewControl : System.Web.UI.UserControl
{
    protected override void OnPreRender(EventArgs e)
    {
        base.OnPreRender(e);
    }

    public string[] Roles
    {
        get
        {
            return this.ViewState["Roles"] as string[];
        }
        set
        {
            this.ViewState["Roles"] = value;
        }
    }

    public Item[] Items
    {
        get
        {
            var list = (Item[])this.ViewState["Items"];
            return list;
        }
        set
        {
            this.ViewState["Items"] = value;
            this.BindItems();
        }
    }

    protected void BindItems()
    {
        var list = this.Items.ToList();

        var root = new TreeNode();

        list.ForEach((n) =>
        {
            var arr = n.Value.Split('_').ToList();
            var node = root;
            for (int i = 0; i < arr.Count; i++)
            {
                var text = arr[i];
                node = node.CheckAndGet(text);
                if (arr.Count - 1 == i) {
                    node.ShowCheckBox = n.Checkable ?? true;
                    node.Value = n.Value;
                    node.Checked = n.Checked ?? false;
                    node.SelectAction = TreeNodeSelectAction.None;
                }  
            }
        });

        list.ForEach((x) =>
        {
            var nodes = root.ChildNodes;
            foreach (TreeNode t in nodes)
            {
                t.FindFillText(x.Value, x.Text);
            }
        });

        this.TreeView1.Nodes.Add(root.ChildNodes[0]);
    }

    public Item[] GetCheckedList()
    {
        var nodes = this.TreeView1.CheckedNodes.Cast<TreeNode>().ToList();
        var items = this.Items.ToList();

        var rets = from n in nodes
                   join i in items on n.Value equals i.Value
                   where n.Checked == true
                   select new Item() { Value = i.Value, Text = i.Text, Checkable = i.Checkable, Checked = n.Checked };
        return rets.ToArray();
    }

    [Serializable]
    public class Item
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public bool? Checked { get; set; }
        public bool? Checkable { get; set; }
    }
}

public static class TreeNodeExtensions
{
    public static TreeNode CheckAndGet(this TreeNode t, string text)
    {
        if (t.Text == text)
            return t;

        foreach (TreeNode c in t.ChildNodes)
        {
            if (c.Text == text)
                return c;
        }

        var n = new TreeNode() { Text = text, ShowCheckBox = false };
        t.ChildNodes.Add(n);
        return n;
    }

    public static void FindAndCheck(this TreeNode t, string value)
    {

        if (t.Value == value)
            t.Checked = true;
        else
        {
            if (t.ChildNodes.Count > 0)
                foreach (TreeNode n in t.ChildNodes)
                    n.FindAndCheck(value);
        }
    }

    public static void FindFillText(this TreeNode t, string value, string text)
    {

        if (t.Value == value)
            t.Text = text;
        else
        {
            if (t.ChildNodes.Count > 0)
                foreach (TreeNode n in t.ChildNodes)
                    n.FindFillText(value, text);
        }
    }

}
