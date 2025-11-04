using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;

namespace DynamicData
{


    public class DynamicDataSitemapProvider : StaticSiteMapProvider
    {
        private readonly object _siteMapLock = new object();
        private SiteMapNode _siteMapRoot;

        public override SiteMapNode BuildSiteMap()
        {
            lock (_siteMapLock)
            {
                if (_siteMapRoot != null)
                {
                    return _siteMapRoot;
                }

                base.Clear();

                CreateSiteMapRoot();
                CreateSiteMapNodes();

                return _siteMapRoot;
            }
        }

        private void CreateSiteMapRoot()
        {
            _siteMapRoot = new SiteMapNode(this, "Tables", "", "fa fa-th | Tables");
            AddNode(_siteMapRoot);
        }

        private void CreateSiteMapNodes()
        {
            /*
            int i = 0;
            Global.DefaultModels.ToList().ForEach(t =>
            {
                i++;
                var key = string.Format("Tables{0}", i);
                var parent = new SiteMapNode(this, key, "", "fa fa-th | " + key);
                AddNode(parent);
                t.VisibleTables.OrderBy(x => x.Name).ToList().ForEach(x =>
                {
                    AddNode(new SiteMapNode(this, x.ListActionPath, x.ListActionPath, x.DisplayName), parent);
                });
            });
            */

            Global.MetaModels
                .SelectMany(x => x.Value.VisibleTables.Select(y => new KeyValuePair<MetaTable, string>(y, x.Key)))
                .OrderBy(x => x.Key.Name)
                .ToList()
                .ForEach(x =>
                {
                    AddNode(new SiteMapNode(this, x.Key.ListActionPath, x.Key.ListActionPath, String.Format("({0}){1}", x.Value, x.Key.DisplayName)), _siteMapRoot);
                });
                
                //.ForEach(x => tableModelDic.Add(x.Value, x.Key));

           
            //Global.DefaultModels.SelectMany(x => x.VisibleTables).OrderBy(x=>x.Name).ToList().ForEach(x =>
            //{
            //    AddNode(new SiteMapNode(this, x.ListActionPath, x.ListActionPath, x.DisplayName), _siteMapRoot);
            //});
           
            /*
            Global.DefaultModels.ForEach(y =>
            {

                var visibleTables = y.VisibleTables;
                if (visibleTables.Count == 0)
                    return;

                visibleTables.ForEach(x =>
                {
                    AddNode(new SiteMapNode(this, x.ListActionPath, x.ListActionPath, x.DisplayName), _siteMapRoot);
                });

            });
             * */
            /*
            var visibleTables = Global.DefaultModel.VisibleTables;
            if (visibleTables.Count == 0)
                return;

            visibleTables.ForEach(x =>
            {
                AddNode(new SiteMapNode(this, x.ListActionPath, x.ListActionPath, x.DisplayName), _siteMapRoot);
            });
             */
        }

        protected override SiteMapNode GetRootNodeCore()
        {
            return BuildSiteMap();
        }
    }
}