using IConnectix.CommonLibrary.Logging.NLogger;
using IConnectix.GameCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace SuperKingdom.Classes
{
    public class SiteLogIdentity : ILogIdentity
    {
        public ISiteCoordinator SiteCoordinator {get; set;}

        public SiteLogIdentity()
        {
        }
        public SiteLogIdentity(ISiteCoordinator sitecoordinator)
        {
            this.SiteCoordinator = sitecoordinator;
        }
        public string GetUsername()
        {
            var user = HttpContext.Current.User;
            if(user==null)return null;

            var site = this.SiteCoordinator.GetSiteName();
            var name = user.Identity.Name;
            
            return string.Format(@"{0}\{1}", site, name);
        }
    }
}
