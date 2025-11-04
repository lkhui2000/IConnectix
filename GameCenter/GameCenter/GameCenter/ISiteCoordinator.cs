using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public interface ISiteCoordinator
    {
        string GetSiteName();

        string GetCurrentSiteDomain();

        DateTime GetSiteLocalTime();

        Site Site { get; }

        Site GetSpecificSite(string name);

        string GetCurrenctCulture();
    }
}
