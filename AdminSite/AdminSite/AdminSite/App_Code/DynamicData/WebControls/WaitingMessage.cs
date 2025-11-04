using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace DynamicData.WebControls
{

    [Serializable]
    public class WaitingMessage
    {
        public string Message { get; set; }
        public bool? Disable { get; set; }
        public int? Timeout { get; set; }
        public string CallBackFunction { get; set; }

    }
    /*
[Serializable]
public class ConfirmMessage
{
    public string Message { get; set; }
    public bool? Disable { get; set; }
    public string FalseCallBack { get; set; }
    public string TrueCallBack { get; set; }
}*/

}