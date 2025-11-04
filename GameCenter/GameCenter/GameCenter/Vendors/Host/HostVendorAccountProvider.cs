using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.GameVendors.Host
{
    public class HostVendorAccountProvider : IGameVendorAccountProvider
    {
        
        public IGameVendorAccount GetGameVendorAccount(string name)
        {
            if (name.ToUpper() == "MAIN")
                return new MainGameVendorAccount();
            return null;
        }


        public IGameVendorSiteGuider GetGameVendorSiteGuider(string accountName)
        {
            return null;
        }
    }
}
