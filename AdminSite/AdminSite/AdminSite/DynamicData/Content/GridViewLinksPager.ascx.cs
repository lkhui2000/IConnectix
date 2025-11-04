using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Linq;
using System.Text.RegularExpressions;
using IConnectix.CommonLibrary.Extensions;

public partial class GridViewLinksPager : System.Web.UI.UserControl 
{

    public readonly Regex SeparatorSpliter = new Regex(@"\s*,\s*");

    private GridView _gridView;

    protected void Page_Load(object sender, EventArgs e) 
    {
        
        Control c = Parent;
        while (c != null) {
            if(c is GridView) {
                _gridView = (GridView)c;
                break;
            }
            c = c.Parent;
        }

        if (!this.IsPostBack && _gridView != null)
            _gridView.PageSize = PageSizeArray.First();
    }

    protected void DropDownListPageSize_SelectedIndexChanged(object sender, EventArgs e) 
    {
        if (_gridView == null) {
            return;
        }


        DropDownList dropdownlistpagersize = (DropDownList)sender;
        _gridView.PageSize = Convert.ToInt32(dropdownlistpagersize.SelectedValue, CultureInfo.CurrentCulture);
        int pageindex = _gridView.PageIndex;
        _gridView.DataBind();
        if (_gridView.PageIndex != pageindex) {
            //if page index changed it means the previous page was not valid and was adjusted. Rebind to fill control with adjusted page
            _gridView.DataBind();
        }
    }

    protected void Page_PreRender(object sender, EventArgs e) 
    {
        if (_gridView != null) {

            this.BindPagers();
            this.BindSizes();

            DropDownListPageSize.SelectedValue = _gridView.PageSize.ToString(CultureInfo.CurrentCulture);
            
        }

    }

    [Serializable]
    public class Pager
    {
        public int Margin { get; set; }
        public int PageIndex { get; set; }
        public int TotalPage { get; set; }
        public int StartBuffer {
            get {
                return ((this.PageIndex + this.Margin > this.TotalPage) ? this.Margin - (this.TotalPage - this.PageIndex) : 0);
            }
        }
        public int Start { 
            get {
                return ((this.PageIndex - this.Margin <= 0) || (this.PageIndex - this.Margin - this.StartBuffer <= 0)) ? 0 : (this.PageIndex - this.Margin) - this.StartBuffer;
            }
        }
        public int End {
            get {
                return ((this.PageIndex + this.Margin > this.TotalPage) || (this.PageIndex + this.Margin + this.EndBuffer > this.TotalPage)) ? this.TotalPage : (this.PageIndex + this.Margin) + this.EndBuffer;
            }
        }
        public int EndBuffer { 
            get {
                return (this.PageIndex - this.Margin <= 0 ? this.Margin - this.PageIndex : 0);
            } 
        }
        public IEnumerable<int> Indexes {
            get {
                for (var i = this.Start; i < this.End; i++) {
                    yield return i;
                }
            }
        }

        public bool ShowPrevMore
        {
            get
            {
                return this.PageIndex - this.Margin - this.StartBuffer > 0; 
            }
        }

        public bool ShowNextMore {
            get {
                return this.PageIndex + this.Margin + this.EndBuffer < this.TotalPage;
            }
        }

        public bool DisableFirst {
            get {
                return PageIndex == 0;
            }
        }

        public bool DisableLast
        {
            get
            {
                return PageIndex == this.TotalPage - 1;
            }
        }

    }

    public Pager PagerInfo
    {
        get {
            var selectedIndex = _gridView.PageIndex;
            var totalPage = _gridView.PageCount;
            var margin = this.PagerMargin.Value;

            return new Pager()
            {
                PageIndex = selectedIndex,
                TotalPage = totalPage,
                Margin = margin,
            };
        }
    }

    protected void BindPagers()
    {
        var pi = this.PagerInfo;
        this.rptPages.DataSource = pi.Indexes.ToList().ConvertAll<ListItem>(x => new ListItem() { Text = (x + 1).ToString(CultureInfo.CurrentCulture), Value = x.ToString(), Selected = x == pi.PageIndex });
        this.rptPages.DataBind();        
    }

    protected void BindSizes() {

        //var sizedString = this.PageSizes;
        //var sizes = SeparatorSpliter.Split(sizedString);

        //var valids = sizes.TakeWhile(x =>
        //{
        //    int o;
        //    return int.TryParse(x, out o);
        //}).ToList().ConvertAll(x => Convert.ToInt32(x));

        //this.DropDownListPageSize.DataSource = valids;
        //this.DropDownListPageSize.DataBind();

        var arr = this.PageSizeArray;
        this.DropDownListPageSize.DataSource = arr;
        this.DropDownListPageSize.DataBind();

    }

    public int? PagerMargin {
        get {
            var pagerMargin = (int?)this.ViewState["pagerMargin"];
            if (pagerMargin == null)
                return 4;
            return pagerMargin;
        }
        set {
            this.ViewState["pagerMargin"] = value;
        }
    }

    
    public string PageSizes {
        get
        {
            var pagesize = (string)this.ViewState["PageSizes"];
            if (pagesize == null)
                return "10,20,30,40";
            return pagesize;
        }
        set
        {
            this.ViewState["PageSizes"] = value;
        }
    }

    protected List<int> PageSizeArray {
        get {
            Func<List<int>> f = new Func<List<int>>(()=>{
                var sizedString = this.PageSizes;
                var sizes = SeparatorSpliter.Split(sizedString);

                var valids = sizes.TakeWhile(x =>
                {
                    int o;
                    return int.TryParse(x, out o);
                }).ToList().ConvertAll(x => Convert.ToInt32(x));
                return valids;                
            });
            return f.GetCache("GridViewsPagersSizes_" + this.PageSizes, TimeSpan.FromDays(1));
        }
    }
    

    protected void rptPages_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int page;
        if (int.TryParse(e.CommandArgument.ToString(), out page))
        {
            _gridView.PageIndex = page;
        }
    }
}
