
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.GameVendors
{
    public interface IGameVendorAccountProvider
    {
        IGameVendorAccount GetGameVendorAccount(string accountName);

        IGameVendorSiteGuider GetGameVendorSiteGuider(string accountName);
    }
}
