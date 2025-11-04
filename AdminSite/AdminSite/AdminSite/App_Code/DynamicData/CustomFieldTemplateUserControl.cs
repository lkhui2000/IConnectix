using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.ComponentModel.Composition;


namespace DynamicData
{
    public class CustomFieldTemplateUserControl : FieldTemplateUserControl
    {
        protected override void OnInit(EventArgs e)
        {
            DependencyComposer.Compose(this);
            base.OnInit(e);
        }
    }


    
    public class NavigatableFieldTemplateUserControl : CustomFieldTemplateUserControl
    {


        private bool IsAllowNavigate()
        {
            return ((this.Column as MetaForeignKeyColumn) != null ? (this.ForeignKeyColumn.ParentTable.Scaffold && this.ForeignKeyColumn.ParentTable.Attributes.IsAllowNavigate())
                : ((this.Column as MetaChildrenColumn) != null ? (this.ChildrenColumn.ChildTable.Scaffold && this.ChildrenColumn.ChildTable.Attributes.IsAllowNavigate()) : true))
                && this.Column.Attributes.IsAllowNavigate();
        }

        public bool AllowNavigation
        {
            get {
                return IsAllowNavigate();
            }
        }
    }

    
}
