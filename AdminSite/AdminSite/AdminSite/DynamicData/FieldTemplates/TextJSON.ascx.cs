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

public partial class TextJSONField : System.Web.DynamicData.FieldTemplateUserControl
{
    private const int MAX_DISPLAYLENGTH_IN_LIST = 25;


    public override string FieldValueString
    {
        get
        {

            string value = base.FieldValueString;

            //if (ContainerType == ContainerType.List && !this.UIHintParam_TextFull())
            //{
            //    if (value != null && value.Length > MAX_DISPLAYLENGTH_IN_LIST)
            //    {
            //        value = value.Substring(0, MAX_DISPLAYLENGTH_IN_LIST - 3) + "...";
            //    }
            //}
            //if (this.UIHintParam_TextNewLineBreak())
            //{
            //    value = value.Replace("\n", "<br/>");
            //}

            var type = this.UIHintParam_TextJSONType();
            var function = this.UIHintParam_TextJSONFunctionName();
            var row = (this.Row as ICustomTypeDescriptor).GetPropertyOwner(null);
            value = type.GetMethod(function).Invoke(null, new object[] { row, this.Server.HtmlDecode(value) }) as string;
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
