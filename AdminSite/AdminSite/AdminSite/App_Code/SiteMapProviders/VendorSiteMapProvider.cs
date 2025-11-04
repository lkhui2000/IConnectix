using DataModels.GameCenterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Data.Entity;

namespace SiteMapProviders
{
    public class VendorSiteMapProvider : AbstractSiteMapProvider
    {


        public override SimpleSiteMap GetSiteMap()
        {
            var table = Global.MetaModels["GameCenter"].GetTable("Vendors");
            var rootTitle = "fa fa-gamepad | " + table.DisplayName;

            var root = new SimpleSiteMap() { Title = rootTitle, Roles = new String[] { }, URL = null, Childs = new List<SimpleSiteMap>() };
            Fillup(root);
            return root;
        }

        //private void Fillup(SimpleSiteMap root)
        //{
        //    var table = Global.MetaModels["GameCenter"].GetTable("Vendors");
        //    var accountTable = Global.MetaModels["GameCenter"].GetTable("VendorAccounts");
        //    var db = new GameCenterDataContext();
        //    root.Childs =  db.Vendors
        //        .Include(x => x.VendorAccounts)
        //        .ToList().ConvertAll(x => new SimpleSiteMap()
        //        {
        //            Title = table.GetDisplayString(x),
        //            URL = table.GetActionPath(PageAction.Details, x),
        //            Childs = x.VendorAccounts.ToList().ConvertAll(z =>
        //            {
        //                return new SimpleSiteMap()
        //                {
        //                    Title = z.Name,
        //                    URL = accountTable.GetActionPath(PageAction.Details, z)
        //                };
        //            })
        //        });
        //}


        private void Fillup(SimpleSiteMap root)
        {
            var table = Global.MetaModels["GameCenter"].GetTable("Vendors");
            var accountTable = Global.MetaModels["GameCenter"].GetTable("VendorAccounts");
            var db = new BackOfficeGameCenterDataContext();

            root.Childs = new List<SimpleSiteMap>();
            root.Childs.Add(new SimpleSiteMap()
            {
                Title = Resources.VendorSiteMapProviderResource.GameVendorList,
                URL = table.ListActionPath,
                Roles = new List<string> { Authorizations.Admin_Support_Vendors_ViewCreateEditDeleteVendor }
            });


            db.Vendors
                .Include(x => x.VendorAccounts)
                .ToList().ForEach(y =>
                {
                    var sm = new SimpleSiteMap()
                    {
                        Title = table.GetDisplayString(y),
                        URL = table.GetActionPath(PageAction.Details, y),
                    };
                    var childs = new List<SimpleSiteMap>();

                    var subscriber = this.GetVendorIntegrationSiteMapSubscriber(y.Code);
                    if (subscriber != null)
                    {
                        var configurationSiteMap = subscriber.GetIntegrationSiteMap();
                        if (configurationSiteMap != null)
                        {
                            configurationSiteMap.InheritRole(Authorizations.Admin_Support_Vendors_ViewCreateEditDeleteVendor);
                            childs.Add(configurationSiteMap);
                        };
                    }
                    childs.AddRange(
                        y.VendorAccounts.ToList().ConvertAll(z => new SimpleSiteMap()
                        {
                            Title = z.Name,
                            URL = accountTable.GetActionPath(PageAction.Details, z)
                        }));
                    sm.Childs = childs;

                    root.Childs.Add(sm);
                });

        }


        private Dictionary<string, IVendorIntegrationSiteMapSubscriber> subscribers = new Dictionary<string, IVendorIntegrationSiteMapSubscriber>();

        private IVendorIntegrationSiteMapSubscriber GetVendorIntegrationSiteMapSubscriber(string vendorCode)
        {
            if (!subscribers.ContainsKey(vendorCode))
            {
                IVendorIntegrationSiteMapSubscriber subscriber = null;

                var container = Global.MEFCompositionContainer;
                lock (container) {
                    subscriber = container.GetExportedValueOrDefault<IVendorIntegrationSiteMapSubscriber>(vendorCode);
                }

                if (subscriber != null)
                    subscribers[vendorCode] = subscriber;
                else
                    return null;
            }
            return subscribers[vendorCode];
        }
    } 
}
