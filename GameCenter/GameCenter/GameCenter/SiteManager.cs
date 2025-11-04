using Autofac;
using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.CommonLibrary.Helpers;

namespace IConnectix.GameCenter
{
    public class SiteManager : ISiteCoordinator, ISiteDataStore
    {
        public ISiteRepository SiteRepository { get; set; }

        public ISiteCoordinator SiteCoordinator { get; set; }

        public SiteManager()
        { 
        }

        private Site _site;
        public Site Site {
            get {
                if (this._site == null) {
                    this._site = this.SiteRepository.GetSite(this.GetCurrentSiteDomain());
                }
                return this._site;
            }
        }

        #region ISiteCoordinator
        
        public string GetSiteName()
        {
            return this.Site.Name;
        }

        public DateTime GetSiteLocalTime()
        {
            return DateTime.UtcNow.AddMinutes((double)this.Site.TimezoneOffset);
        }

        public string GetCurrentSiteDomain()
        {
            return HttpContext.Current.GetHostName();
        }

        public Site GetSpecificSite(string name)
        {
            return this.SiteRepository.GetSite(name: name);
        }

        public string GetCurrenctCulture()
        {
            return CultureHelper.GetCurrentCulture();
        }


        #endregion

        #region ISiteDataStore

        public ICollection<Bank> GetBanks(string currencyCode) 
        {
            return SiteRepository.GetCurrencyAssociatedBanks(this.Site.Name, currencyCode);
        }

        public ICollection<Nation> GetNations()
        {
            return this.SiteRepository.GetNations();
        }

        public ICollection<Currency> GetCurrencies(bool includeAssociatedBank = false)
        {
            return this.SiteRepository.GetCurrencies(this.SiteCoordinator.GetSiteName(), includeAssociatedBank);
        }

        public ICollection<Language> GetLanguages()
        {
            return this.SiteRepository.GetLanguages();
        }


        #endregion









    }
}
