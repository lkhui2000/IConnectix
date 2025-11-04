using IConnectix.CommonLibrary.Extensions;
using IConnectix.GameCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SuperKingdom.Views.Shared
{
    public class _LanguagePartial : WebViewPage
    {
        public SiteManager SiteManager { get; set; }

        public ICollection<LanguageItem> Languages { get; set; }

        public _LanguagePartial()
        {
            this.SiteManager = DependencyResolver.Current.GetService<SiteManager>();

            var ub = new UriBuilder(HttpContext.Current.Request.Url);
            var qs = HttpUtility.ParseQueryString(HttpContext.Current.Request.Url.Query);

            var current = "zh-cn";//CultureHelper.GetCurrentUICulture().ToLower();
            var langs = this.SiteManager.GetLanguages().ToList().Where(x => x.Code.ToLower() == current).ToList();
            this.Languages = langs.ConvertAll(x =>
            {
                qs["language"] = x.Code;
                ub.Query = qs.ToString();
                return new LanguageItem()
                {
                    Code = x.Code,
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
        public string Code { get; set; }

        public string Text { get; set; }

        public string URI { get; set; }

        public bool Selected { get; set; }
    }
}