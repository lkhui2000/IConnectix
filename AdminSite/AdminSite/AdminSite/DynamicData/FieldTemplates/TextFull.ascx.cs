using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using IConnectix.CommonLibrary.DynamicData;

public partial class TextFullField : System.Web.DynamicData.FieldTemplateUserControl {
    private const int MAX_DISPLAYLENGTH_IN_LIST = 60;

   /* public override string FieldValueString {
           get {
            string value = base.FieldValueString;
          if (ContainerType == ContainerType.List) {
                 if(value != null && value.Length > MAX_DISPLAYLENGTH_IN_LIST) {
                    value = value.Substring(0, MAX_DISPLAYLENGTH_IN_LIST - 3) + "...";
                 }
            
             }
            return value;
        }
    }
    */

    public override string FieldValueString
    {
        get {
            var value = base.FieldValueEditString;
            if (this.UIHintParam_TextNewLineBreak()) {
                value = value.Replace("\n", "<br/>");
            }
            return value;
        }
    }
    public override Control DataControl {
        get {
            return Literal1;
        }
    }

}
