using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity.Core.Objects.DataClasses;
//using System.Data.Objects;
//using System.Data.Objects.DataClasses;
using System.Web.DynamicData;
using System.Web.UI;
using System.Web.UI.WebControls;

using IConnectix.CommonLibrary.DynamicData;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DataAnnotations;
using DynamicData;


public partial class ManyToManyField : NavigatableFieldTemplateUserControl //System.Web.DynamicData.FieldTemplateUserControl
{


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
        DataList1.DataSource = ReadOnlyPopulation(entityCollection);
        DataList1.DataBind();
    }


    private object ReadOnlyPopulation(object list)
    {
        var type = this.UIHintParam_ManyToManyReadOnlyPopulationType();
        var fname = this.UIHintParam_ManyToManyReadOnlyPopulationFunctionName();

        if (type == null && string.IsNullOrEmpty(fname)) return list;

        var method = type.GetMethod(fname);

        return method.Invoke(null, new object[] { list });
    }


    //public string Separator
    //{
    //    get{
    //        if (this.ViewState["Separator"] == null)
    //        {
    //            this.ViewState["Separator"] = this.GetUIHintParameter<string>("Separator") ?? "";
    //        }
    //        return this.ViewState["Separator"] as string;
    //    }
    //}

    public string GetDisplayName( object o)
    {
        return this.Column.Table.GetDisplayString(o);
    }
    public override Control DataControl
    {
        get
        {
            return DataList1;
        }
    }


}
