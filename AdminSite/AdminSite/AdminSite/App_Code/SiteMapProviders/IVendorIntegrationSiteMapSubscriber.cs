using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
namespace SiteMapProviders
{
    public interface IVendorIntegrationSiteMapSubscriber
    {
        SimpleSiteMap GetIntegrationSiteMap();
    }
}
