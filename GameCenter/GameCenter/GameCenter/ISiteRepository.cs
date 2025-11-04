using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace IConnectix.GameCenter
{
    public interface ISiteRepository
    {
        Site GetSite(string domain = null, string name = null);

        ICollection<Bank> GetCurrencyAssociatedBanks(string siteName, string currencyCode);

        ICollection<Currency> GetCurrencies(string siteName, bool includeAssociateBanks = false);

        ICollection<Nation> GetNations();

        ICollection<Language> GetLanguages();

        ICollection<Bank> GetBanks(string currencyCode, bool includeAssociateCurrencies = false);

    }
}
