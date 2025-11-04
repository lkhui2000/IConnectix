using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



public class MySiteMapDataSource : SiteMapDataSource
{
    public override System.Collections.IList GetList()
    {
        this.OnDataSourceChanged(EventArgs.Empty);
        return base.GetList();
    }

    public override DataSourceView GetView(string viewName)
    {
        return base.GetView(viewName);
    }

    protected override void OnDataSourceChanged(EventArgs e)
    {
        base.OnDataSourceChanged(e);
    }

}
public class BootstrapCollapsableMenu : Menu
{
    
    
    private void BuildGroup(MenuItem item, HtmlTextWriter w)
    {
        // Start panel panel-default
        //var active = this.GetSelectStatusClass(item);

        w.AddAttribute(HtmlTextWriterAttribute.Class, "panel panel-default");
        w.RenderBeginTag(HtmlTextWriterTag.Div);
                
        this.BuildHead(item, w);
        this.BuildContent(item, w);

        w.RenderEndTag();
        w.WriteLine();
    }

    private void BuildHead(MenuItem item, HtmlTextWriter w)
    {
        // Start panel panel-heading

        var selected = this.IsSelfOrChildSelected(item);


        w.AddAttribute(HtmlTextWriterAttribute.Class, "panel-heading " + (selected ? "active" : ""));
        w.RenderBeginTag(HtmlTextWriterTag.Div);

        var title = this.GetTitle(item);
        var icon = this.GetIcon(item);
  
        if (item.ChildItems.Count > 0)
        {
            w.AddAttribute("data-toggle", "collapse");
            w.AddAttribute("data-parent", ".accordion");
            w.AddAttribute("aria-expanded", selected ? "true" : "false");
            w.AddAttribute(HtmlTextWriterAttribute.Class, selected ? "" : "collapsed");
            w.AddAttribute(HtmlTextWriterAttribute.Href, "#" + HttpUtility.UrlEncode(title.Replace(" ", "_")).Replace("%", "_"));
        }
        else
        {
            w.AddAttribute(HtmlTextWriterAttribute.Href, item.NavigateUrl);
        }

        w.RenderBeginTag(HtmlTextWriterTag.A);

        this.BuildIcon(icon, w);

        w.WriteEncodedText(title);

        if (item.ChildItems.Count > 0) 
            this.AddDirectionIcon(w);

        w.RenderEndTag();

        w.RenderEndTag();
        // End panel panel-heading
    }

    private void AddDirectionIcon(HtmlTextWriter w)
    {
        w.AddAttribute(HtmlTextWriterAttribute.Class, "direction");
        w.RenderBeginTag(HtmlTextWriterTag.I);
        w.RenderEndTag();
        w.Write(" ");
    }

    private void BuildIcon(string icon, HtmlTextWriter w)
    {
        if (string.IsNullOrEmpty(icon)) return;

        w.AddAttribute(HtmlTextWriterAttribute.Class, icon);
        w.RenderBeginTag(HtmlTextWriterTag.I);
        w.RenderEndTag();
        w.Write(" ");
    }

    private string GetIcon(MenuItem item)
    {
        var a =  item.Text.Split('|');
        return a.Length == 2 ? a[0] : string.Empty;
    }

    private string GetTitle(MenuItem item)
    {
        var a = item.Text.Split('|');
        return a.Length == 2 ? a[1] : item.Text;
    }

    private void BuildContent(MenuItem item, HtmlTextWriter w)
    {
        // Start panel-collapse
        var title = this.GetTitle(item);
        var selected = this.IsSelfOrChildSelected(item);
        

        w.WriteLine();
        w.AddAttribute(HtmlTextWriterAttribute.Class, "panel-collapse " + (selected && item.ChildItems.Count > 0 ? "collapse in" : "collapse"));
        w.AddAttribute(HtmlTextWriterAttribute.Id, HttpUtility.UrlEncode(title.Replace(" ", "_")).Replace("%", "_"));
        w.RenderBeginTag(HtmlTextWriterTag.Div);

        // Start panel-body
        w.WriteLine();
        w.AddAttribute(HtmlTextWriterAttribute.Class, "panel-body");
        w.RenderBeginTag(HtmlTextWriterTag.Div);
        this.BuildContentChilds(item, w);
        w.RenderEndTag();
        w.WriteLine();

        w.RenderEndTag();
        w.WriteLine();
        // End panel-collapse
    }


    private void BuildContentChilds(MenuItem item, HtmlTextWriter w, int level=0)
    {
        var selected = this.IsSelfOrChildSelected(item);

        w.AddAttribute(HtmlTextWriterAttribute.Id, this.GetUniqueId(item));
        w.AddAttribute(HtmlTextWriterAttribute.Class, (level == 0 || selected ? "collapse in" : "collapse"));
        w.AddAttribute("aria-expanded", selected ? "true" : "false");
        w.RenderBeginTag(HtmlTextWriterTag.Ul);

        foreach (MenuItem i in item.ChildItems)
        {
            //w.AddAttribute(HtmlTextWriterAttribute.Class, i.Selected ? "active" : "");
            w.RenderBeginTag(HtmlTextWriterTag.Li);
            this.BuildContentChildsItem(i, w, level);
            w.RenderEndTag();
        }

        w.RenderEndTag();
    }

    private void BuildContentChildsItem(MenuItem item, HtmlTextWriter w, int level)
    {
        w.WriteLine();

        BuildExpander(item, w);

        w.AddAttribute(HtmlTextWriterAttribute.Title, item.ToolTip);
        w.AddAttribute(HtmlTextWriterAttribute.Href, item.NavigateUrl);
        w.AddAttribute(HtmlTextWriterAttribute.Class, item.Selected ? "active" : "");
        w.RenderBeginTag(HtmlTextWriterTag.A);
        w.Write(item.Text);
        w.RenderEndTag();

        if (item.ChildItems.Count > 0) {
            BuildContentChilds(item, w, ++level);
        }

        w.WriteLine();
    }

    private void BuildExpander(MenuItem item, HtmlTextWriter w)
    {
        var selected = this.IsSelfOrChildSelected(item);
        var gotChilds = item.ChildItems.Count > 0;


        //w.AddAttribute(HtmlTextWriterAttribute.Title, item.ToolTip);
        //w.AddAttribute(HtmlTextWriterAttribute.Href, item.NavigateUrl);
        //w.AddAttribute(HtmlTextWriterAttribute.Class, item.Selected ? "active" : "");

        w.AddAttribute(HtmlTextWriterAttribute.Class, "expand " + (gotChilds ? "expandable " : "") + (selected ? "" : "collapsed ") + (item.Selected ? "active" : ""));
        if (gotChilds) {
            w.AddAttribute("data-toggle", "collapse");
            w.AddAttribute("aria-expanded", selected ? "true" : "false");
            w.AddAttribute("aria-controls", this.GetUniqueId(item));
            w.AddAttribute(HtmlTextWriterAttribute.Href, "#" + this.GetUniqueId(item));
        }
        w.RenderBeginTag(HtmlTextWriterTag.A);
        w.Write("&nbsp;");
        //w.Write(gotChilds ? " + " : "&nbsp;");
        w.RenderEndTag();
    }

    private string GetUniqueId(MenuItem item)
    {
        var parentCode = String.Format("id{0}", item.Parent == null ? 0 : item.Parent.Text.GetHashCode());
        var itemCode = string.Format("{0}{1}", parentCode, item.Text.GetHashCode());
        return itemCode;

    }

    private void BuildItems(MenuItemCollection items, HtmlTextWriter w)
    {
        if (items.Count > 0)
        {
            //w.AddAttribute(HtmlTextWriterAttribute.Class, "nav navbar-nav accordion panel-group");
            w.AddAttribute(HtmlTextWriterAttribute.Class, "accordion panel-group");
            w.RenderBeginTag(HtmlTextWriterTag.Div);
            
            foreach (MenuItem item in items[0].ChildItems)
            {
                this.BuildGroup(item, w);
            }

            w.RenderEndTag();
        }
    }

    private string GetItemClass(Menu menu, MenuItem item)
    {
        string str = string.Empty;
        if (item != null)
        {
            if (((item.Depth < menu.StaticDisplayLevels) && (menu.StaticItemTemplate != null)) || ((item.Depth >= menu.StaticDisplayLevels) && (menu.DynamicItemTemplate != null)))
            {
                str = string.Empty;
            }
            else if (this.IsLink(item))
            {
                str = string.Empty;
            }
            string selectStatusClass = this.GetSelectStatusClass(item);
            if (!string.IsNullOrEmpty(selectStatusClass))
            {
                str = str + " " + selectStatusClass;
            }
        }
        return str.Trim();
    }

    private string GetSelectStatusClass(MenuItem item)
    {
        string str = string.Empty;
        if ((item.Selected || this.IsChildItemSelected(item)) || this.IsParentItemSelected(item))
        {
            str = "active";
        }
        return str.Trim();
    }


    public Dictionary<object, bool> dicSelfOrChildSelected = new Dictionary<object, bool>();

    private bool IsSelfOrChildSelected(MenuItem item)
    {
        if (!dicSelfOrChildSelected.ContainsKey(item))
            dicSelfOrChildSelected[item] = (item.Selected || this.IsChildItemSelected(item));
            
        return dicSelfOrChildSelected[item];

        //return ((item.Selected || this.IsChildItemSelected(item)) );
        //return ((item.Selected || this.IsChildItemSelected(item)) || this.IsParentItemSelected(item));
    }

    private bool IsChildItemSelected(MenuItem item)
    {
        bool flag = false;
        if ((item != null) && (item.ChildItems != null))
        {
            flag = this.IsChildItemSelected(item.ChildItems);
        }
        return flag;
    }

    private bool IsChildItemSelected(MenuItemCollection items)
    {
        if (items != null)
        {
            foreach (MenuItem item in items)
            {
                if (item.Selected || this.IsChildItemSelected(item.ChildItems))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private bool IsLink(MenuItem item)
    {
        if ((item == null) || !item.Enabled)
        {
            return false;
        }
        if (string.IsNullOrEmpty(item.NavigateUrl))
        {
            return item.Selectable;
        }
        return true;
    }

    private bool IsParentItemSelected(MenuItem item)
    {
        bool flag = false;
        if ((item == null) || (item.Parent == null))
        {
            return flag;
        }
        return (item.Parent.Selected || this.IsParentItemSelected(item.Parent));
    }

    protected override void Render(HtmlTextWriter writer)
    {
        this.BuildItems(base.Items, writer);
    }

    public override void RenderBeginTag(HtmlTextWriter writer)
    {
    }

    public override void RenderEndTag(HtmlTextWriter writer)
    {
    }



    public enum MenuItemType
    {
        Root,
        Normal,
        Split
    }
}


public static class HelperExtensionMethods
{
    // Methods
    public static void WriteTargetAttribute(this HtmlTextWriter writer, string targetValue)
    {
        if ((writer != null) && !string.IsNullOrEmpty(targetValue))
        {
            if (targetValue.Equals("_blank", StringComparison.OrdinalIgnoreCase))
            {
                string str = "window.open(this.href, '_blank', ''); return false;";
                writer.WriteAttribute("onclick", str);
                writer.WriteAttribute("onkeypress", str);
            }
            else
            {
                writer.WriteAttribute("target", targetValue);
            }
        }
    }
}