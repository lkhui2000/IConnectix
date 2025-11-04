using System;
using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Web.DynamicData;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;

using IConnectix.CommonLibrary.Extensions;

public partial class NamesEditorField : System.Web.DynamicData.FieldTemplateUserControl
{
    private const int MAX_DISPLAYLENGTH_IN_LIST = 200;

    public override string FieldValueString
    {
        get
        {
            string value = base.FieldValueString;
            if (ContainerType == ContainerType.List)
            {
                if (value != null && value.Length > MAX_DISPLAYLENGTH_IN_LIST)
                {
                    value = value.Substring(0, MAX_DISPLAYLENGTH_IN_LIST - 3) + "...";
                }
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

    protected override void OnDataBinding(EventArgs e)
    {
        
        if (!String.IsNullOrEmpty(FieldValueString))
        {
            var val = this.Server.HtmlDecode(FieldValueString);
            Literal1.Text = GetCurrentCultureValue(val, "", "en-us");
            Literal2.Text = GetCurrentCultureValue(val, "", "zh-cn");
        }

    }


    public static string GetCurrentCultureValue(string values, string defaultValue, string culture)
    {
        Func<string> func = (() =>
        {
            string cul = String.IsNullOrEmpty(culture) ? "en-us" : culture.ToLower();
            if (values == null) return defaultValue;

            Regex r = new Regex(@"\s*" + cul + @"\s*=\s*([^" + separator + @"]*)\s*" + separator + @"*\s*", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline);
            //Regex r = new Regex(@"\s*" + cul + @"\s*=\s*([^;]*)\s*;*\s*", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Singleline);
            MatchCollection ms = r.Matches(values);
            return ms.Count > 0 ? NamesEditorField.UnescapeValue(ms[0].Groups[1].Value) : defaultValue;
        });

        
        return func.GetCache(values + defaultValue + culture, slidingExpiration: TimeSpan.FromHours(1));
    }

    public static string separator = "$";
    public static string separatorEscape = "###";

    public static string EscapeValue(string text)
    {
        return text.Replace(separator, separatorEscape);
    }


    public static string UnescapeValue(string text)
    {
        return text.Replace(separatorEscape, separator);
    }


}
