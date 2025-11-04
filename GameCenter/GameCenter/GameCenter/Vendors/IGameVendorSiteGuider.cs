using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IConnectix.GameCenter.GameVendors
{
    public interface IGameVendorSiteGuider
    {
        GameVendorActionResult AccessMemberHomePage(GameVendorAccountMember member, HttpContext context, string culture = "en-us");

        GameVendorActionResult AccessAnonmyousPage(HttpContext context, string culture = "en-us");
    }
}
