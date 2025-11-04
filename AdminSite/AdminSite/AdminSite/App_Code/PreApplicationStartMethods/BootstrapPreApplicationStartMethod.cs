using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace PreApplicationStartMethods
{
    [assembly: PreApplicationStartMethod(typeof(BootstrapPreApplicationStartMethod), "Start")]
    public class BootstrapPreApplicationStartMethod
    {
        
        public static void Start()
        {
            ScriptResourceDefinition definition = new ScriptResourceDefinition
            {
                Path = "~/Content/Bootstrap/js/bootstrap.min.js",
                DebugPath = "~/Content/Bootstrap/js/bootstrap.js",
                //CdnPath = "http://ajax.aspnetcdn.com/ajax/bootstrap/3.2.0/bootstrap.min.js",
                //CdnDebugPath = "http://ajax.aspnetcdn.com/ajax/bootstrap/3.2.0/bootstrap.js",
                CdnSupportsSecureConnection = false,
                LoadSuccessExpression = "window.jQuery.fn.carousel"
            };
            ScriptManager.ScriptResourceMapping.AddDefinition("bootstrap", definition);
        }
    } 
}
