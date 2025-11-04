using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Caching;

using System.ComponentModel.Composition;


namespace SiteMapProviders
{


    public abstract class AbstractSiteMapProvider : StaticSiteMapProvider //XmlSiteMapProvider 
    {

        private readonly object _siteMapLock = new object();
        private SiteMapNode _siteMapRoot;



        public override SiteMapNodeCollection GetChildNodes(SiteMapNode node)
        {
            if (node != null && node.IsAccessibleToUser(HttpContext.Current)) {
                return base.GetChildNodes(node);    
            }
            this.RemoveNode(node);
            return null;
        }

        public override SiteMapNode GetParentNode(SiteMapNode node)
        {
            return base.GetParentNode(node);
        }

        public override SiteMapNode BuildSiteMap()
        {
            lock (this)
            {
                if (_siteMapRoot != null)
                {
                    return _siteMapRoot;
                }
                base.Clear();
                
                var siteMap = this.GetSiteMap();

                BuildSiteMapRoot(siteMap);
                BuildSiteMapNodes(siteMap, _siteMapRoot);

                return _siteMapRoot;
            }
        }
        private object oo = new object();
        protected override void Clear()
        {
            lock (oo) {
                _siteMapRoot = null;
                base.Clear();
            }
        }

        //public override bool IsAccessibleToUser(HttpContext context, SiteMapNode node)
        //{
        //    if (node.Roles == null || node.Roles.Count == 0) return true;
        //    foreach (string role in node.Roles)
        //    {
        //        if (context.User.IsInRole(role))
        //            return true;
        //    }
        //    //var accesible = base.IsAccessibleToUser(context, node);
        //    return false;
        //}

        private void BuildSiteMapNodes(SimpleSiteMap siteMap, SiteMapNode parentNode)
        {
            siteMap.Childs.ToList().ForEach(x =>
            {
                var node = new SiteMapNode(this, x.URL, x.URL, x.Title) { Roles = x.Roles == null ? null : x.Roles.ToArray() };
                
                if (node.IsAccessibleToUser(HttpContext.Current)) 
                {
                    parentNode.ChildNodes.Add(node);
                    AddNode(node, parentNode);
                    //AddNode(node, _siteMapRoot);
                    
                    if (x.Childs != null && x.Childs.Count() > 0) 
                    {
                        node.ChildNodes = new SiteMapNodeCollection();
                        BuildSiteMapNodes(x, node);
                    }
                }
            });
        }

        private void BuildSiteMapRoot(SimpleSiteMap siteMap)
        {
            _siteMapRoot = new SiteMapNode(this, siteMap.Title, siteMap.URL ?? siteMap.Title, siteMap.Title) { Roles = siteMap.Roles.ToArray() };
            _siteMapRoot.ChildNodes = new SiteMapNodeCollection();
            AddNode(_siteMapRoot);
        }

        public abstract SimpleSiteMap GetSiteMap();

        protected override SiteMapNode GetRootNodeCore()
        {
            this.Clear();
            _siteMapRoot = null;
            return BuildSiteMap();
        }



        
    }

}