using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

namespace IConnectix.CommonLibrary.DataAnnotations
{
    [AttributeUsage(AttributeTargets.Class)]
    public class HighlighAttribute : Attribute
    {
        public HighlighAttribute(Type type, string functionName)
        {
            this.Type = type;
            this.FunctionName = functionName;
        }

        public Type Type { get; set; }

        public string FunctionName { get; set; }
    }

    public static class HighlighExtensions
    {
        public static string GetHighlighCssClass(this Highligh hl)
        {
            var highlighclass = "dd-gridview-row-highligh ";
            switch (hl)
            {
                case Highligh.Danger:
                    return highlighclass + "dd-danger";
                case Highligh.Info:
                    return highlighclass + "dd-info";
                case Highligh.Warning:
                    return highlighclass + "dd-warning";
                case Highligh.Success:
                    return highlighclass + "dd-success";
                case Highligh.Primary:
                    return highlighclass + "dd-primary";
                default:
                    return "";
            }
        }
    }

    public static class MetaTableExtensions
    {
        public static Highligh Highligthing(this MetaTable table, object o)
        {
            var verify = table.Attributes.OfType<HighlighAttribute>().FirstOrDefault<HighlighAttribute>();
            if (verify == null) return Highligh.None;

            var vFunc = verify.Type.GetMethod(verify.FunctionName);
            if (vFunc == null) return Highligh.None;

            return (Highligh)vFunc.Invoke(null, new object[] { o });
        }
    }

    public enum Highligh
    {
        None = 0,
        Primary,
        Success,
        Info,
        Warning,
        Danger
    }
}