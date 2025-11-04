using IConnectix.CommonLibrary.DynamicData;
using System;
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

    public interface IFieldQueryableFilterUserControlDefaultValue
    {
        void SetForeignKeyValue(string value);
        
    }
    public class FieldDynamicFilter : Control, IFilterExpressionProvider
    {
        private HttpContextBase _context;
        private IQueryableDataSource _dataSource;
        private Func<MetaColumn, string, QueryableFilterUserControl> _filterLoader;
        private CustomQueryableFilterUserControl _filterUserControl;

        public event EventHandler FilterChanged;

        public FieldDynamicFilter()
            : this(new Func<MetaColumn, string, QueryableFilterUserControl>(FieldDynamicFilter.CreateUserControl))
        {
        }

        internal FieldDynamicFilter(Func<MetaColumn, string, QueryableFilterUserControl> filterLoader)
        {
            this._filterLoader = filterLoader;
        }

        private void Child_FilterChanged(object sender, EventArgs e)
        {
            EventHandler filterChanged = this.FilterChanged;
            if (filterChanged != null)
            {
                filterChanged(sender, e);
            }
        }

        internal static QueryableFilterUserControl CreateUserControl(MetaColumn column, string filterUiHint)
        {
            if (string.IsNullOrEmpty(filterUiHint))
            {
                if (column is MetaForeignKeyColumn)
                    return column.Model.FilterFactory.CreateFilterControl(column, "ForeignKey");
                else
                    return column.Model.FilterFactory.CreateFilterControl(column, null);
            }
            return column.Model.FilterFactory.CreateFilterControl(column, filterUiHint);
        }


        public void Initialize(IQueryableDataSource dataSource)
        {
            this._dataSource = dataSource;
            this.EnsureInit(dataSource);
        }


        private void EnsureInit(IQueryableDataSource dataSource)
        {
            if (this._filterUserControl == null)
            {
                this.Column = this.Table.GetColumn(this.DataField);
                this._filterUserControl = this._filterLoader(this.Column, this.FilterUIHint) as CustomQueryableFilterUserControl;
                this._filterUserControl.Initialize(this.Column, dataSource, this.Context);
                this._filterUserControl.FilterChanged += new EventHandler(this.Child_FilterChanged);
                this._filterUserControl.IsUseUnderFieldTemplateUserControl = true;
                this.Controls.Add(this._filterUserControl);
            }
        }

        protected override void Render(HtmlTextWriter writer)
        {
            if (base.DesignMode)
            {
                writer.Write("[" + base.GetType().Name + "]");
            }
            else
            {
                base.Render(writer);
            }
        }


        private void Page_InitComplete(object sender, EventArgs e)
        {
            this.EnsureInit(this._dataSource);
        }


        IQueryable IFilterExpressionProvider.GetQueryable(IQueryable source)
        {
            return this._filterUserControl.GetQueryable(source);
        }


        void IFilterExpressionProvider.Initialize(IQueryableDataSource dataSource)
        {
            if (dataSource == null)
            {
                throw new ArgumentNullException("dataSource");
            }
            this._dataSource = dataSource;
            this.Page.InitComplete += new EventHandler(this.Page_InitComplete);
        }

        protected internal MetaColumn Column { get; set; }

        internal HttpContextBase Context
        {
            get
            {
                return (this._context ?? new HttpContextWrapper(HttpContext.Current));
            }
            set
            {
                this._context = value;
            }
        }

        [Category("Data"), DefaultValue("")]
        public string DataField
        {
            get
            {
                object obj2 = this.ViewState["DataField"];
                if (obj2 != null)
                {
                    return (string)obj2;
                }
                return string.Empty;
            }
            set
            {
                this.ViewState["DataField"] = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Control FilterTemplate
        {
            get
            {
                return this._filterUserControl;
            }
        }

        [DefaultValue(""), Category("Behavior")]
        public string FilterUIHint
        {
            get
            {
                object obj2 = this.ViewState["FilterUIHint"];
                if (obj2 != null)
                {
                    return (string)obj2;
                }
                return string.Empty;
            }
            set
            {
                this.ViewState["FilterUIHint"] = value;
            }
        }

        [DefaultValue(""), Category("Behavior")]
        public string DefaultValue
        {
            get
            {
                object obj2 = this.ViewState["DefaultValue"];
                if (obj2 != null)
                {
                    return (string)obj2;
                }
                return string.Empty;
            }
            set
            {
                this.ViewState["DefaultValue"] = value;
            }
        }

        public void SetForeignKeyValue(string value)
        {
            var d = this._filterUserControl as IFieldQueryableFilterUserControlDefaultValue;
            if (d != null)
                d.SetForeignKeyValue(value);

        }

        public MetaTable Table
        {
            get;
            set;
        }


    }

}
