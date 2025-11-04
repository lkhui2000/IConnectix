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

public partial class TextField : System.Web.DynamicData.FieldTemplateUserControl
{
    private const int MAX_DISPLAYLENGTH_IN_LIST = 25;


    public override string FieldValueString
    {
        get
        {

            string value = base.FieldValueString;
            if (ContainerType == ContainerType.List && !this.UIHintParam_TextFull())
            {
                if (value != null && value.Length > MAX_DISPLAYLENGTH_IN_LIST)
                {
                    value = value.Substring(0, MAX_DISPLAYLENGTH_IN_LIST - 3) + "...";
                }
            }
            if (this.UIHintParam_TextNewLineBreak())
            {
                value = value.Replace("\n", "<br/>");
            }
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
