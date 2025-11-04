using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

/// <summary>
/// Summary description for PageBase
/// </summary>
public partial class PageBase : Page
{
    protected override void OnLoadComplete(EventArgs e)
    {

        var updatepanal = this.Page.FindControl<UpdatePanel>((y) =>
        {
            return true;
        });

        base.OnLoadComplete(e);

        if (updatepanal == null) return;

        ScriptManager.RegisterClientScriptBlock(this, typeof(UpdatePanel), updatepanal.ClientID + "__1", "function PostBackAction(p){__doPostBack('" + updatepanal.ClientID + "', p)};", true);
        ScriptManager.RegisterClientScriptBlock(this, typeof(UpdatePanel), updatepanal.ClientID + "__2", "function RefreshQueryableDataSource(){PostBackAction('RefreshQueryableDataSource');};", true);

        var eventTarget = this.Request["__EVENTTARGET"];
        var eventArgument = this.Request["__EVENTARGUMENT"];

        if (eventTarget != updatepanal.ClientID) return;

        var method = this.Page.GetType().GetMethod(eventArgument);

        if (method != null)
            method.Invoke(this, null);
    }

    //protected string FormatExceptionMessage(Exception e)
    //{
    //    if (e == null) return null;
    //    return this.FormatExceptionMessage(e as DbEntityValidationException);
    //}

    //protected string FormatExceptionMessage(DbEntityValidationException e)
    //{
    //    if (e == null) return null;
    //    return String.Join(@"\n", e.EntityValidationErrors.ToList().ConvertAll(x =>
    //        string.Join("", x.ValidationErrors.ToList().ConvertAll(y => y.ErrorMessage))
    //    ));
    //}

    public void RefreshQueryableDataSource()
    {
        var controls = this.FindControlsTypeof<IQueryableDataSource>(10);
        controls.ForEach(x => x.RaiseViewChanged());
    }


}

public static class ControlExtensions
{
    public static T FindControl<T>(this Control control, string id) where T : class
    {
        return (control.FindControl(id) as T);
    }

    public static T FindControl<T>(this Control control, Func<T, bool> comparison) where T : class
    {
        foreach (Control control2 in control.Controls)
        {
            T arg = control2 as T;
            if ((arg != null) && comparison(arg))
            {
                return arg;
            }
            arg = control2.FindControl<T>(comparison);
            if (arg != null)
            {
                return arg;
            }
        }
        return default(T);
    }

    public static T FindControlTypeOf<T>(this Control control, int level = 1) where T : class
    {
        if (level > 0)
            foreach (Control c in control.Controls)
            {
                T arg = c as T;
                if (arg != null)
                {
                    return arg;
                }
                arg = c.FindControlTypeOf<T>(level - 1);
                if (arg != null)
                    return arg;

            }
        return default(T);
    }

    public static List<T> FindControlsTypeof<T>(this Control control, int level = 5) where T : class 
    {
        var list = new List<T>();
        if (level <= 0) {
            return list;
        }

        foreach (Control c in control.Controls) 
        {
            T arg = c as T;
            if (arg != null) {
                list.Add(arg);
            }
            var found = c.FindControlsTypeof<T>(level - 1);
            list.AddRange(found);
        }
        return list;
    }

}
