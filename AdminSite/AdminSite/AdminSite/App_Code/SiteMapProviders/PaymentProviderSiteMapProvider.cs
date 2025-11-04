using DataModels.GameCenterModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData;
using System.Data.Entity;
using System.ComponentModel.Composition;

namespace SiteMapProviders
{

    public class PaymentProviderSiteMapProvider : AbstractSiteMapProvider
    {


        private void Fillup(SimpleSiteMap root)
        {
            var table = Global.MetaModels["GameCenter"].GetTable("PaymentProviders");
            var accountTable = Global.MetaModels["GameCenter"].GetTable("PaymentAccounts");
            var db = new BackOfficeGameCenterDataContext();

            root.Childs = new List<SimpleSiteMap>();
            root.Childs.Add(new SimpleSiteMap()
            {
                Title = Resources.PaymentProviderSiteMapProviderResource.PaymentProviderList,
                URL = table.ListActionPath,
                Roles = new List<string> { Authorizations.Admin_Support_PaymentProviders_ViewCreateEditDeletePaymentProvider }
            });


            db.PaymentProviders
                .Include(x => x.PaymentAccounts)
                .ToList().ForEach(y =>
                {
                    var sm = new SimpleSiteMap()
                    {
                        Title = table.GetDisplayString(y),
                        URL = table.GetActionPath(PageAction.Details, y),
                    };
                    var childs = new List<SimpleSiteMap>();

                    var subscriber = GetPaymentProviderConfigurationSiteMapSubscriber(y.Code);
                    if (subscriber != null) {
                        var configurationSiteMap = subscriber.GetIntegrationSiteMap();
                        if (configurationSiteMap != null)
                        {
                            configurationSiteMap.InheritRole(Authorizations.Admin_Support_PaymentProviders_AccessPaymentProviderIntegration);
                            childs.Add(configurationSiteMap);
                        };
                    }
                    childs.AddRange(
                        y.PaymentAccounts.ToList().ConvertAll(z => new SimpleSiteMap()
                        {
                            Title = z.Name,
                            URL = accountTable.GetActionPath(PageAction.Details, z)
                        }));
                    sm.Childs = childs;

                    root.Childs.Add(sm);
                });
 
        }


        private Dictionary<string, IPaymentProviderIntegrationSiteMapSubscriber> subscribers = new Dictionary<string, IPaymentProviderIntegrationSiteMapSubscriber>();

        private IPaymentProviderIntegrationSiteMapSubscriber GetPaymentProviderConfigurationSiteMapSubscriber(string paymentProviderCode)
        {
            if (!subscribers.ContainsKey(paymentProviderCode)) {
                var container = Global.MEFCompositionContainer;
                lock (container) {
                    var subscriber = container.GetExportedValueOrDefault<IPaymentProviderIntegrationSiteMapSubscriber>(paymentProviderCode);
                    if (subscriber != null)
                        subscribers[paymentProviderCode] = subscriber;
                    else
                        return null;
                }
            }
            return subscribers[paymentProviderCode];
        }


        public override SimpleSiteMap GetSiteMap()
        {
            var table = Global.MetaModels["GameCenter"].GetTable("PaymentProviders");
            var rootTitle= "fa fa-money | " + table.DisplayName;


            var root = new SimpleSiteMap() { Title = rootTitle, Roles = new String[] { }, URL = null, Childs = new List<SimpleSiteMap>() };
            Fillup(root);
            return root;
        }

    }


}