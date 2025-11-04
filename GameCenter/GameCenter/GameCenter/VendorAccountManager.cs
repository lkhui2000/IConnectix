using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IConnectix.GameCenter.GameVendors;
using IConnectix.GameCenter.DataModels;

using Autofac;
using System.Web.Routing;
using System.Web;
using IConnectix.GameCenter.Vendors.MVC.Controllers;
using IConnectix.GameCenter.GameVendors.RouteHandllers;

namespace IConnectix.GameCenter
{
    public class VendorAccountManager : IVendorAccountAssociator, IMemberGameVendorAccountSearcher, IGamesVendorAccessURLGenerator
    {
        public ISiteCoordinator SiteCoordinator { get; set; }

        public IVendorAccountRepository VendorRepository { get; set; }

        #region IVendorAccountAssociator
        
        public bool IsAssociatedMemberOfGameVendorAccount(Member member, VendorAccount account)
        {
            var isAssociated = this.VendorRepository.IsAssocitedMemberOfVendorAccount(this.SiteCoordinator.GetSiteName(), member.ID, account.Name);
            return isAssociated;
        }

        public Result AssociateMemberWithGameVendorAccount(Member member, VendorAccount account)
        {
            var gameVendorAccount = account.ToGameVendorAccount();
            var gameVendorMember = member.ToGameVendorMember();

            var result = gameVendorAccount.CreateMember(gameVendorMember);

            if (!result.Success)
                return result.ToActionResult();

            var repositoryResult = this.VendorRepository.AssociateMemberWithVendorAccount(member, account);

            return repositoryResult;
        }

        public Result AssociateMemberWithGameVendorAccountIfRelationNotExists(Member member, VendorAccount account)
        {
            if (this.IsAssociatedMemberOfGameVendorAccount(member, account))
                return Result.ReturnSuccess();
            return this.AssociateMemberWithGameVendorAccount(member, account);
        }

        public ICollection<VendorAccount> GetMemberAssociatedVendorAccounts(Member member)
        {
            return this.VendorRepository.GetMemberAssociatedVendorAccounts(member);
        }

        #endregion

        #region IMemberGameVendorAccountSearcher

        public VendorAccount GetMemberTransferableVendorAccount(string accountName)
        {
            var siteName = this.SiteCoordinator.GetSiteName();
            return this.VendorRepository.GetVendorAccount(siteName, accountName, isMemberTransferable:true);
        }

        public ICollection<VendorAccount> GetMemberTransferableVendorAccounts() 
        { 
            var siteName = this.SiteCoordinator.GetSiteName();
            return this.VendorRepository.GetVendorAccounts(siteName, true);
        }

        public VendorAccount GetMemberPlayableGameVendorAccount(string accountName)
        {
            var siteName = this.SiteCoordinator.GetSiteName();
            return this.VendorRepository.GetVendorAccount(siteName, accountName, isGameAccount:true);
        }

        public ICollection<VendorAccount> GetMemberPlayableGameVendorAccounts()
        {
            var siteName = this.SiteCoordinator.GetSiteName();
            return this.VendorRepository.GetVendorAccounts(siteName, isGameAccount:true);
        }

        #endregion

        #region IGamesVendorAccessURLGenerator
        

        public string GamesAccessRouteName
        {
            get
            {
                return "GamesAccessRoute";
            }
        }

        public string GetGameVendorAccessFullURL(VendorAccount account)
        {
            var virtualPath = this.GetGameVendorAccessVirtualPath(account);
            var isSecure = this.SiteCoordinator.Site.UsingSSL ?? false;
            var domain = this.SiteCoordinator.GetCurrentSiteDomain();

            return string.Format("http{0}://{1}{2}", isSecure ? "s" : "", domain, virtualPath);            
        }

        public string GetGameVendorAccessVirtualPath(VendorAccount account)
        {
            var r = RouteTable.Routes.GetVirtualPath(HttpContext.Current.Request.RequestContext, this.GamesAccessRouteName, new RouteValueDictionary(new { account = account.Name }));
            return (r == null) ? string.Empty : r.VirtualPath;
        }

        public void RegisterGameAccessRoute(RouteCollection routes, string siteName, bool webForm, bool mvc)
        {
            var c = this.SiteCoordinator;
            var site = c.GetSpecificSite(siteName);

            if (webForm == mvc == true) throw new InvalidOperationException("cannot register webform and mvc together.");

            if (webForm)
                GamesVendorAccessRouteHandler.RegisterRoute(routes, site.GameVendorMemberURLFormat);

            if (mvc)
                GameVendorAccessController.ConfigureGamesRoute(routes, site.GameVendorMemberURLFormat);
        }

        #endregion
    }

    public interface IMemberGameVendorAccountSearcher
    {
        VendorAccount GetMemberTransferableVendorAccount(string accountName);
        ICollection<VendorAccount> GetMemberTransferableVendorAccounts();

        VendorAccount GetMemberPlayableGameVendorAccount(string accountName);

        ICollection<VendorAccount> GetMemberPlayableGameVendorAccounts();
        //VendorAccount GetPlayableGameVendorAccount(string accountName);
    }

    public interface IVendorAccountAssociator // IVendorManager
    {
        bool IsAssociatedMemberOfGameVendorAccount(Member member, VendorAccount account);
        Result AssociateMemberWithGameVendorAccount(Member member, VendorAccount account);
        Result AssociateMemberWithGameVendorAccountIfRelationNotExists(Member member, VendorAccount account);
        ICollection<VendorAccount> GetMemberAssociatedVendorAccounts(Member member);
    }

    public interface IGamesVendorAccessURLGenerator
    {
        string GamesAccessRouteName { get;  }

        //string GetGameAccessURL(string domain, bool isSecure, object o);

        string GetGameVendorAccessFullURL(VendorAccount account);

        string GetGameVendorAccessVirtualPath(VendorAccount account);

        void RegisterGameAccessRoute(RouteCollection routes, string siteName, bool webForm, bool mvc);

    }

}
