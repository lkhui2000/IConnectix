using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;

namespace SiteMapProviders
{
    public class CustomXmlSiteMapProvider : XmlSiteMapProvider
    {

        public override SiteMapNode RootNode
        {
            get
            {
                this.Clear();
                this.BuildSiteMap();
                return base.RootNode;
            }
        }
        






    }
}
