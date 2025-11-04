using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.DynamicData;
using DynamicData;
using System.ComponentModel;

public partial class CustomFieldField : System.Web.DynamicData.FieldTemplateUserControl
{
    private const int MAX_DISPLAYLENGTH_IN_LIST = 25;


    public override string FieldValueString
    {
        get
        {

            string value = base.FieldValueString;


            var type = this.UIHintParam_CustomType();
            var function = this.UIHintParam_CustomFieldFunctionName();
            var row = (this.Row as ICustomTypeDescriptor).GetPropertyOwner(null);
            value = type.GetMethod(function).Invoke(null, new object[] { row }) as string;
            return value;
        }
    }


    public override Control DataControl
    {
        get
        {
            return Literal1;
        }
    }

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
    }



}
