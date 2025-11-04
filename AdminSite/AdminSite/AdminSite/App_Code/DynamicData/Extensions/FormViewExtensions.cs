using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using System.Linq;
using System.Web.UI.WebControls;
using System.Collections.Specialized;
using System.Web.DynamicData;
using IConnectix.CommonLibrary.DataAnnotations;




public static class FormViewExtensions
{

    public static object GetDataKeys(this FormView formView)
    {
        if (formView.DataKey.Values.Count == 1)
            return formView.DataKey.Value;

        return String.Join(",", formView.DataKeyNames.Select(x => { return string.Format(@"""{0}"": ""{1}""", x, formView.DataKey.Values[x]); }).ToList());
    }


    public static object GetDataKeys(this IOrderedDictionary odic)
    {
        var list  = new Dictionary<object, object>();   
        foreach (var key in odic.Keys)
        {
            list[key] = odic[key];
        }
        return String.Join(",", list.Select(x => string.Format(@"""{0}"": ""{1}""", x.Key, x.Value)));
    }

}