using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.GameVendors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public static class DataModelExtensions  
    {
        public static IGameVendorAccountProvider ToVendorAccountProvider(this Vendor vendor)
        {
            return DependencyFactory.Resolve<IGameVendorAccountProvider>(vendor.Code);
        }

        public static IGameVendorAccount ToGameVendorAccount(this VendorAccount account)
        {
            var p = DependencyFactory.Resolve<IGameVendorAccountProvider>(account.VendorCode);
            return p.GetGameVendorAccount(account.Name);
        }

        public static IGameVendorSiteGuider ToGameVendorSiteGuider(this VendorAccount account)
        {
            var p = DependencyFactory.Resolve<IGameVendorAccountProvider>(account.VendorCode);
            return p.GetGameVendorSiteGuider(account.Name);
        }

        public static string GetGameVendorAccessFullURL(this VendorAccount account)
        {
            var p = DependencyFactory.Resolve<IGamesVendorAccessURLGenerator>();
            return p.GetGameVendorAccessFullURL(account);
        }

        public static string GetGameVendorAccessVirtualPath(this VendorAccount account)
        {
            var p = DependencyFactory.Resolve<IGamesVendorAccessURLGenerator>();
            return p.GetGameVendorAccessVirtualPath(account);
        }

        public static GameVendorAccountMember ToGameVendorMember(this Member member)
        {
            return new GameVendorAccountMember()
            {
                ID = member.ID,
                Code = member.Code,
                CurrencyCode = member.CurrencyCode,
                Email = member.Email,
                FullName = member.FullName,
                Gender = member.Gender ?? true,
                SiteName = member.SiteName,
                Password = member.Password
            };
        }

        public static Member ToMember(this GameVendorAccountMember member)
        {
            var manager = DependencyFactory.Resolve<MemberManager>();
            return manager.GetMember(member.Code, member.ID,member.Email);
        }

        //public static ActionResult ConvertToActionResult(this GameVendorActionResult r)
        //{
            //return new ActionResult(r.Success, r.Exception, r.ValidationResults);
        //}

        //public static ActionResult<R> ConvertToActionResult<R>(this GameVendorActionResult<R> r)
        //{
        //    return new ActionResult<R>(r.Success, r.Return, r.Exception, r.ValidationResults);
        //}
    }
}
