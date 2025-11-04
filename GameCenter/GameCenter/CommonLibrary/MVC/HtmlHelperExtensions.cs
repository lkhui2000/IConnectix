using IConnectix.CommonLibrary.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using System.Web.Mvc.Html;


namespace IConnectix.CommonLibrary.MVC
{
     
    public static class RenderPartialLocalizeExtensions
    {
        public static void RenderPartialLocalize(this HtmlHelper htmlHelper, string partialViewName)
        {
            RenderPartialLocalize(htmlHelper, partialViewName, null, htmlHelper.ViewData);
        }


        public static void RenderPartialLocalize(this HtmlHelper htmlHelper, string partialViewName, object model)
        {
            RenderPartialLocalize(htmlHelper, partialViewName, null, htmlHelper.ViewData);
        }


        public static void RenderPartialLocalize(this HtmlHelper htmlHelper, string partialViewName, ViewDataDictionary viewData)
        {
            RenderPartialLocalize(htmlHelper, partialViewName, null, viewData);
        }


        public static void RenderPartialLocalize(this HtmlHelper htmlHelper, string partialViewName, object model, ViewDataDictionary viewData)
        {
            var culture = CultureHelper.GetCurrentCulture();
            var culturePartialViewName = partialViewName + "." + culture;

            if (ViewEngines.Engines.FindPartialView(htmlHelper.ViewContext, culturePartialViewName).View != null)
                htmlHelper.RenderPartial(culturePartialViewName, model, viewData);
            else
                htmlHelper.RenderPartial(partialViewName, model, viewData);
        }
    }

    public static class PartialLocalizeExtensions
    {

        public static MvcHtmlString PartialLocalize(this HtmlHelper htmlHelper, string partialViewName)
        {
            return PartialLocalize(htmlHelper, partialViewName, null, htmlHelper.ViewData);
        }


        public static MvcHtmlString PartialLocalize(this HtmlHelper htmlHelper, string partialViewName, object model)
        {
            return PartialLocalize(htmlHelper, partialViewName, model, htmlHelper.ViewData);
        }


        public static MvcHtmlString PartialLocalize(this HtmlHelper htmlHelper, string partialViewName, ViewDataDictionary viewData)
        {
            return PartialLocalize(htmlHelper, partialViewName, null, viewData);
        }


        public static MvcHtmlString PartialLocalize(this HtmlHelper htmlHelper, string partialViewName, object model, ViewDataDictionary viewData)
        {
            var culture = CultureHelper.GetCurrentCulture();
            var culturePartialViewName = partialViewName + "." + culture;
            
            if(ViewEngines.Engines.FindPartialView(htmlHelper.ViewContext, culturePartialViewName).View != null)
                return htmlHelper.Partial(culturePartialViewName, model, viewData);

            return htmlHelper.Partial(partialViewName, model, viewData);
        }
    }

}
