using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using DynamicData;

namespace SiteMapProviders.PaymentProviderSiteMapSubscribers
{

    [Export("AG", typeof(IVendorIntegrationSiteMapSubscriber))]
    public class AGIntegrationSiteMapSubscriber : IVendorIntegrationSiteMapSubscriber
    {
        
        public SimpleSiteMap GetIntegrationSiteMap()
        {
            //PaymentPay365
            var model = Global.MetaModels["VendorAG"];

            var sitemap = new SimpleSiteMap()
            {
                Title = Resources.VendorSiteMapProviderResource.Integrations,
                URL = model.GetTablesListPath(),
                Childs = new List<SimpleSiteMap>()
            };
            model.VisibleTables.ToList().ForEach(x => {
                sitemap.Childs.Add(new SimpleSiteMap()
                {
                    Title = x.DisplayName,
                    URL = x.ListActionPath,
                });
            });
            return sitemap;
        }
    }

}

