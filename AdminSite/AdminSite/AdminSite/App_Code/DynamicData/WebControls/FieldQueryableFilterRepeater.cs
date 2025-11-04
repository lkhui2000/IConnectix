using IConnectix.CommonLibrary.DynamicData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DynamicData.WebControls
{

    [PersistChildren(false), ParseChildren(true)]
    public class FieldQueryableFilterRepeater : Control, IFilterExpressionProvider
    {
        public readonly Regex SeparatorSpliter = new Regex(@"\s*,\s*");

        private List<FieldDynamicFilter> _filters;
        private IQueryableDataSource _dataSource;
        private bool _initialized = false;
        public FieldQueryableFilterRepeater()
        {
            this._filters = new List<FieldDynamicFilter>();
        }


        protected override void OnPreRender(EventArgs e)
        {
            if (this._filters.Count == 0)
            {
                this.Visible = false;
            }
            base.OnPreRender(e);
        }



        [Browsable(false)] 
        [TemplateContainer(typeof(INamingContainer))]
        [DefaultValue(null)]
        [PersistenceMode(PersistenceMode.InnerProperty)]
        public virtual ITemplate ItemTemplate
        {
            get;
            set;
        }

        IQueryable IFilterExpressionProvider.GetQueryable(IQueryable source)
        {
            foreach (FieldDynamicFilter filter in this._filters)
            {
                source = ((IFilterExpressionProvider)filter).GetQueryable(source);
            }
            return source;
        }

        public void Initialize()
        {
            this.DoInitialize(this._dataSource);
        }

        void IFilterExpressionProvider.Initialize(System.Web.UI.WebControls.IQueryableDataSource dataSource)
        {
            if (dataSource == null)
            {
                throw new ArgumentNullException("dataSource");
            }
            if (this.ItemTemplate != null)
            {
                this._dataSource = dataSource;
                this.Page.InitComplete += new EventHandler(this.Page_InitComplete);
            }
        }



        [IDReferenceProperty(typeof(QueryableFilterUserControl)), Category("Behavior"), DefaultValue("FieldDynamicFilterContainerId"), Themeable(false)]
        public string FieldDynamicFilterContainerId
        {
            get
            {
                string str = this.ViewState["__FieldDynamicFilterContainerId"] as string;
                if (!string.IsNullOrEmpty(str))
                {
                    return str;
                }
                return "FieldDynamicFilterContainerId";
            }
            set
            {
                this.ViewState["__FieldDynamicFilterContainerId"] = value;
            }
        }


        [IDReferenceProperty(typeof(QueryableFilterUserControl)), Category("Behavior"), DefaultValue("FieldContainerId"), Themeable(false)]
        public string FieldContainerId
        {
            get
            {
                string str = this.ViewState["__FieldContainerId"] as string;
                if (!string.IsNullOrEmpty(str))
                {
                    return str;
                }
                return "FieldContainerId";
            }
            set
            {
                this.ViewState["__FieldContainerId"] = value;
            }
        }


        public MetaTable Table
        {
            get;
            set;
        }

        public string FiltersString
        {
            get;
            set;
        }

        private string[] GetFilterStringArray() 
        { 
			return SeparatorSpliter.Split(this.FiltersString);
        }

        //public string ForeignKeysString
        //{
        //    get;
        //    set;
        //}

        //private string[] GetForeignKeysStringArray()
        //{
        //    return SeparatorSpliter.Split(this.ForeignKeysString);
        //}


        public MetaForeignKeyColumn ForeignKeyColumn
        {
            get;
            set;
        }

        protected void DoInitialize(IQueryableDataSource dataSource)
        {
            if (this._initialized) return;

            var metaTable = this.Table;
            var filters = this.GetFilterStringArray();
            var fcolumn = this.ForeignKeyColumn;
            //var fColumns = this.GetForeignKeysStringArray();

            var columns = metaTable.Columns.Where(x => filters.Any(y => y == x.Name) || (fcolumn != null && fcolumn.Name == x.Name));

            int num = 0;

            foreach (MetaColumn column in columns)
            {
                FilterRepeaterItem container = new FilterRepeaterItem
                {
                    DataItemIndex = num,
                    DisplayIndex = num
                };
                num++;
                this.ItemTemplate.InstantiateIn(container);
                this.Controls.Add(container);
                FieldDynamicFilter item = container.FindControl(this.FieldDynamicFilterContainerId) as FieldDynamicFilter;
                if (item == null)
                {
                    throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, "Could not find the control in template.", new object[] { this.ID, typeof(QueryableFilterUserControl).FullName, this.FieldDynamicFilterContainerId }));
                }
                item.Table = this.Table;
                item.DataField = column.Name;
                item.FilterUIHint = (fcolumn.Name == column.Name) ? "Hidden" : column.FilterUIHint;

                var fieldContainer = container.FindControl(this.FieldContainerId);
                if (fieldContainer != null) {
                    fieldContainer.Visible = (fcolumn.Name != column.Name);
                }

                container.DataItem = column;
                container.DataBind();
                //container.DataItem = null;
                this._filters.Add(item);
            }
            this._filters.ForEach(x => x.Initialize(dataSource));

            this._initialized = true;
 
        }

        protected void Page_InitComplete(object sender, EventArgs e)
        {
            this.DoInitialize(this._dataSource);
        }

        //public string ForeignKeysValue
        //{
        //    get;
        //    set;
        //}

        public void SetForeignKeyValue(string value)
        {
            var column = this._filters.Where(x => x.Column.Name == this.ForeignKeyColumn.Name)
                .FirstOrDefault();

            column.SetForeignKeyValue(value);
        }

        private class FilterRepeaterItem : Control, IDataItemContainer, INamingContainer
        {
            public object DataItem { get; internal set; }

            public int DataItemIndex { get; internal set; }

            public int DisplayIndex { get; internal set; }
        }
    }
}
