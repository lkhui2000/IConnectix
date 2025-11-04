using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public interface ISiteDataStore
    {
        ICollection<Nation> GetNations();

        ICollection<Currency> GetCurrencies(bool includeAssociatedBank = false);

        ICollection<Language> GetLanguages();

        ICollection<Bank> GetBanks(string currencyCode);

    }

}
