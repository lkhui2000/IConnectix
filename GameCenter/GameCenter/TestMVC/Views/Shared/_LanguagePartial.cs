using IConnectix.GameCenter;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Helpers;

namespace SuperKingdom.Views.Shared
{
    public class _LanguagePartial : WebViewPage
    {
        public SiteManager SiteManager { get; set; }

        public ICollection<LanguageItem> Languages { get; set; }

        public _LanguagePartial() {
            this.SiteManager = DependencyResolver.Current.GetService<SiteManager>();

            var ub = new UriBuilder(HttpContext.Current.Request.Url);
            var qs = HttpUtility.ParseQueryString(HttpContext.Current.Request.Url.Query);

            var current = CultureHelper.GetCurrentUICulture().ToLower();
            var langs = this.SiteManager.GetLanguages().ToList();
            this.Languages = langs.ConvertAll(x =>
            {
                qs["language"] = x.Code;
                ub.Query = qs.ToString();
                return new LanguageItem()
                {
                    Text = x.GetCultureName(),
                    URI = ub.ToString(), 
                    Selected = x.Code.ToLower() == current
                };
            });
            
        }
        public override void Execute()
        {
        }
    }

    public class LanguageItem
    {
        public string Text { get; set; }

        public string URI { get; set; }

        public bool Selected { get; set; }
    }

}