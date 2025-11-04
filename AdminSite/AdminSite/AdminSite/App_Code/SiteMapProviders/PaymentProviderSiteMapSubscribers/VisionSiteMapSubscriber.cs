using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using DynamicData;

namespace SiteMapProviders.PaymentProviderSiteMapSubscribers
{

    [Export("Vision", typeof(IPaymentProviderIntegrationSiteMapSubscriber))]
    public class VisionSiteMapSubscriber : IPaymentProviderIntegrationSiteMapSubscriber
    {
        
        public SimpleSiteMap GetIntegrationSiteMap()
        {
            var model = Global.MetaModels["PaymentVision"];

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

