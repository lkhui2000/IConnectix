using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Web;
using DynamicData;

namespace SiteMapProviders.PaymentProviderSiteMapSubscribers
{

    [Export("IMKENO", typeof(IVendorIntegrationSiteMapSubscriber))]
    public class IMKENOIntegrationSiteMapSubscriber : IVendorIntegrationSiteMapSubscriber
    {

        public SimpleSiteMap GetIntegrationSiteMap()
        {
            
            var model = Global.MetaModels["VendorIMKENO"];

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

