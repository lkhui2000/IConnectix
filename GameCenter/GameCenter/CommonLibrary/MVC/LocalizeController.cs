using IConnectix.CommonLibrary.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;




namespace IConnectix.CommonLibrary.MVC
{
    public class LocalizeController : Controller
    {
        protected override IAsyncResult BeginExecuteCore(AsyncCallback callback, object state)
        {
            

            /*
            string cultureName = null;
             
            // Attempt to read the culture cookie from Request
            HttpCookie cultureCookie = Request.Cookies["_culture"];
            if (cultureCookie != null)
                cultureName = cultureCookie.Value;
            else
                cultureName = Request.UserLanguages != null && Request.UserLanguages.Length > 0 ? Request.UserLanguages[0] : null;
            */

            var qsCulture = this.GetCultureFromQueryString();
            if (qsCulture != null) CultureHelper.SetCulture(qsCulture);

            string cultureName = qsCulture ?? this.GetCultureFromCookies() ?? this.GetCultureFromHeader();

            // Validate culture name
            cultureName = CultureHelper.GetImplementedCulture(cultureName); // This is safe

            // Modify current thread's cultures            
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo(cultureName);
            Thread.CurrentThread.CurrentUICulture = Thread.CurrentThread.CurrentCulture;

            return base.BeginExecuteCore(callback, state);
        }

        private string GetCultureFromQueryString()
        {
            var queryKey = "language";
            var value = this.Request.QueryString[queryKey];
            return value == string.Empty ? null : value;
        }

        private string GetCultureFromCookies()
        {
            HttpCookie cultureCookie = Request.Cookies["_culture"];
            if (cultureCookie != null)
                return cultureCookie.Value;
            return null;
        }

        private string GetCultureFromHeader()
        {
            return Request.UserLanguages != null && Request.UserLanguages.Length > 0 ? Request.UserLanguages[0] /* obtain it from HTTP header AcceptLanguages */: null;
        }

        protected internal LocalizeViewResult LocalizeView(string viewName, string masterName, object model)
        {
            if (model != null) base.ViewData.Model = model;
            var culture= CultureHelper.GetCurrentCulture();
            var result = new LocalizeViewResult()
            {
                Culture = culture,
                ViewName = viewName,
                MasterName = masterName,
                ViewData = base.ViewData,
                TempData = base.TempData,
                ViewEngineCollection = this.ViewEngineCollection
            };
            return result;
        }

        protected internal LocalizePartialViewResult LocalizePartialView(string viewName, object model)
        {
            if (model != null) base.ViewData.Model = model;
            var culture= CultureHelper.GetCurrentCulture();
            var result = new LocalizePartialViewResult()
            {
                Culture = culture,
                ViewName = viewName,
                ViewData = base.ViewData,
                TempData = base.TempData,
                ViewEngineCollection = this.ViewEngineCollection
            };
            return result;

        }

        protected internal LocalizePartialViewResult LocalizePartialView(string viewName)
        {
            return this.LocalizePartialView(viewName, null);
        }
        protected internal LocalizePartialViewResult LocalizePartialView(object model)
        {
            return this.LocalizePartialView(null, model);
        }

        protected internal LocalizeViewResult LocalizeView(object model)
        {
            return this.LocalizeView(null, null, model);
        }

        protected internal LocalizeViewResult LocalizeView()
        {
            return this.LocalizeView(null, null, null);
        }

        protected override ViewResult View(string viewName, string masterName, object model)
        {
            return LocalizeView(viewName, masterName, model);
            //return base.View(viewName, masterName, model);
        }

        protected override PartialViewResult PartialView(string viewName, object model)
        {
            return LocalizePartialView(viewName, model);
            //return base.PartialView(viewName, model);
        }
    }

    public class LocalizePartialViewResult : PartialViewResult
    {
        public string Culture { get; set; }

        protected override ViewEngineResult FindView(ControllerContext context)
        {
            var viewName = base.ViewName + (String.IsNullOrEmpty(this.Culture)?"":"." + this.Culture);
            var result = base.ViewEngineCollection.FindPartialView(context, viewName);
            if (result.View != null)
                return result;

            return base.FindView(context);
        }

    }

    public class LocalizeViewResult : ViewResult
    {
        public string Culture { get; set; }
        protected override ViewEngineResult FindView(ControllerContext context)
        {
            var viewName = base.ViewName + (String.IsNullOrEmpty(this.Culture)?"":"." + this.Culture);
            var result = base.ViewEngineCollection.FindView(context, viewName, this.MasterName);
            if (result.View != null)
                return result;

            return base.FindView(context);
        }


    }
}
