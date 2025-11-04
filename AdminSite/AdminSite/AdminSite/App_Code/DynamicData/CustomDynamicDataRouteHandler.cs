using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

namespace DynamicData
{
    public class CustomDynamicDataRouteHandler : DynamicDataRouteHandler
    {
        public string ModelName { get; set; }
        protected override string GetCustomPageVirtualPath(MetaTable table, string viewName)
        {
            string format = "{0}CustomPages/{3}/{1}/{2}.aspx";
            return string.Format(CultureInfo.InvariantCulture, format, new object[] { this.Model.DynamicDataFolderVirtualPath, table.Name, viewName, this.ModelName });
            //return base.GetCustomPageVirtualPath(table, viewName);
        }
    }
}
