using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using DynamicData;

namespace SiteMapProviders.PaymentProviderSiteMapSubscribers
{

    [Export("IBC", typeof(IVendorIntegrationSiteMapSubscriber))]
    public class IBCIntegrationSiteMapSubscriber : IVendorIntegrationSiteMapSubscriber
    {
        


        public SimpleSiteMap GetIntegrationSiteMap()
        {
            //PaymentPay365
            var model = Global.MetaModels["VendorIBC"];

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

