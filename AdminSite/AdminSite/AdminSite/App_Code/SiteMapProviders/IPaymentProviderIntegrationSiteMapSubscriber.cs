using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace SiteMapProviders
{
    public interface IPaymentProviderIntegrationSiteMapSubscriber
    {
        SimpleSiteMap GetIntegrationSiteMap();
    }



}