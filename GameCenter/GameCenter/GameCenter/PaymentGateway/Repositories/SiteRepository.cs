using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;


using IConnectix.GameCenter.DataModels;

namespace IConnectix.GameCenter.Repositories
{
    public class SiteRepository : ISiteRepository
    {

        public Site GetSite(string domain = null, string name = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var sites = from s in db.Sites
                                .Include(x => x.SiteDomains)
                                .Include(x => x.Currencies)
                            where (name == null || s.Name == name) && (domain == null || s.SiteDomains.Any(x => x.Domain == domain))
                             
                            select s;
                return sites.FirstOrDefault();
            }
        }

        public ICollection<Bank> GetCurrencyAssociatedBanks(string siteName, string currencyCode)
        {
            using(var db = new GameCenterDBContext())
            {
                var banks = from b in db.Banks
                            .Include(x => x.Currencies)
                            where (b.Active == true) && b.Currencies.Any(y => y.Code == currencyCode)
                            select b;

                return banks.ToList();
            };
        }

        public ICollection<Currency> GetCurrencies(string siteName, bool includeAssociateBanks = false)
        {
            using (var db = new GameCenterDBContext())
            {
                var currencises = db.Currencies.AsQueryable();
                currencises.Include(x => x.Banks);
                if (includeAssociateBanks)
                    currencises = currencises.Include(x => x.Banks.Where(y => y.Active == true));
                return currencises.Where(x => x.Sites.Any(y => y.Name == siteName)).ToList();
            }
        }


        public ICollection<Nation> GetNations()
        {
            using (var db = new GameCenterDBContext())
            {
                var list = from i in db.Nations
                           select i;
                return list.ToList();
            }
        }

        public ICollection<Language> GetLanguages()
        {
            using (var db = new GameCenterDBContext())
            {
                var list = from i in db.Languages
                           select i;
                return list.ToList();
            }
        }

        public ICollection<Bank> GetBanks(string currencyCode, bool includeAssociateCurrencies = false)
        {
            using (var db = new GameCenterDBContext())
            {
                var banks = db.Banks.AsQueryable();
                banks = banks.Where(x => x.Active ?? false);
                if (includeAssociateCurrencies)
                    banks = banks.Include(x => x.Currencies.Where(y => y.Active == true));
                return banks.ToList();
            }
        }
    }
}
