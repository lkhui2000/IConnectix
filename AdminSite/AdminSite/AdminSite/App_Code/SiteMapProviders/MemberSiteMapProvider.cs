using DataModels.GameCenterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Web;
using System.Web.DynamicData;
using System.Web.Routing;

namespace SiteMapProviders
{
    public class MemberSiteMapProvider : AbstractSiteMapProvider
    {


        public override SimpleSiteMap GetSiteMap()
        {
            var table = Global.MetaModels["GameCenter"].GetTable("Members");
            var rootTitle = "fa fa-users | " + table.DisplayName;

            var root = new SimpleSiteMap() { Title = rootTitle, Roles = new String[] { }, URL = null, Childs = new List<SimpleSiteMap>() };

            this.FillUpRootSiteMap(root);

            return root;
        }

        private void FillUpRootSiteMap(SimpleSiteMap root)
        {
            var siteTable = Global.MetaModels["GameCenter"].GetTable("Sites");
            var memberTable = Global.MetaModels["GameCenter"].GetTable("Members");
            var db = new BackOfficeGameCenterDataContext();


            var siteSummary = db.Members.Include(x => x.Site)
                .GroupBy(x => x.Site)
                .Select(x => new { Site = x.Key, Count = x.Count() });
            root.Childs = siteSummary.ToList().ConvertAll(x => new SimpleSiteMap()
            {
                Title = String.Format("{0}({1})", siteTable.GetDisplayString(x.Site), x.Count),
                URL = memberTable.GetActionPath(PageAction.List, new RouteValueDictionary() { { "SiteName", "Development" } }),
            });
        }
    }
}
