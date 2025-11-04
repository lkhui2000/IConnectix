using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using DynamicData;

namespace SiteMapProviders.PaymentProviderSiteMapSubscribers
{

    [Export("Pay365", typeof(IPaymentProviderIntegrationSiteMapSubscriber))]
    public class PAY365SiteMapSubscriber : IPaymentProviderIntegrationSiteMapSubscriber
    {
        
        public SimpleSiteMap GetIntegrationSiteMap()
        {
            //PaymentPay365
            var model = Global.MetaModels["PaymentPay365"];

            var sitemap = new SimpleSiteMap()
            {
                Title = Resources.PaymentProviderSiteMapProviderResource.Integrations,
                URL = model.GetTablesListPath(),
                Childs = new List<SimpleSiteMap>()
            };
            model.VisibleTables.ToList().ForEach(x => {
                sitemap.Childs.Add(new SimpleSiteMap()
                {
                    Title = x.DisplayName,
                    URL = x.ListActionPath
                });
            });
            return sitemap;
        }
    }
}

