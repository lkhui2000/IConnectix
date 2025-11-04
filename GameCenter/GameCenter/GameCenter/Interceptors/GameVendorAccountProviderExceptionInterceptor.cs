using Castle.DynamicProxy;
using IConnectix.GameCenter.GameVendors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IConnectix.CommonLibrary.Extensions;
using IConnectix.GameCenter.Extensions;


using IConnectix.GameCenter.Resources;
using IConnectix.GameCenter.DataModels;

using IConnectix.CommonLibrary.Logging;

namespace IConnectix.GameCenter.Interceptors
{
    public class GameVendorSiteGuiderExceptionProxy : IGameVendorSiteGuider
    {
        private IGameVendorSiteGuider gameVendorSiteGuider { get; set; }

        public GameVendorSiteGuiderExceptionProxy(IGameVendorSiteGuider gameVendorSiteGuider)
        {
            this.gameVendorSiteGuider = gameVendorSiteGuider; 
        }

        public GameVendorActionResult AccessMemberHomePage(GameVendorAccountMember member, System.Web.HttpContext context, string culture = "en-us")
        {
            return this.gameVendorSiteGuider.AccessMemberHomePage(member, context, culture);
        }

        public GameVendorActionResult AccessAnonmyousPage(System.Web.HttpContext context, string culture = "en-us")
        {
            return this.gameVendorSiteGuider.AccessAnonmyousPage(context, culture);
        }
    }

    public class GameVendorAccountExceptionProxy : IGameVendorAccount
    {
        public string AccountName {
            get {
                return string.Empty;
            }
        }
        private IGameVendorAccount gameVendorAccount { get; set; }
        public GameVendorAccountExceptionProxy(IGameVendorAccount gva)
        {
            this.gameVendorAccount = gva;
        }
        public GameVendorActionResult<bool> IsMemberExist(GameVendorAccountMember m)
        {
            var result = new Func<GameVendorActionResult<bool>>(() =>
            {
                return this.gameVendorAccount.IsMemberExist(m);
            }).CallWithTryCatchEnvelope();

            if (!result.Success || result.Exception != null)
            {
                result.Exception.LogIt(this.gameVendorAccount.AccountName + " IsMemberExist failed", refTableName: RefTable.Enums.Member, refID: m.ID);

                return new GameVendorActionResult<bool>(false, GameVendorAccountExceptionProxyResource.IsMemberExist);
            }
            return result.Return;
        }

        public GameVendorActionResult CreateMember(GameVendorAccountMember m)
        {
            var result = new Func<GameVendorActionResult>(() =>
            {
                return this.gameVendorAccount.CreateMember(m);
            }).CallWithTryCatchEnvelope();

            if (result.Success) return result.Return;

            result.Exception.LogIt(this.gameVendorAccount.AccountName + " CreateMember failed", refTableName: RefTable.Enums.Member, refID: m.ID);
            return new GameVendorActionResult(GameVendorAccountExceptionProxyResource.CreateMember);
        }

        public GameVendorActionResult<decimal> GetMemberBalance(GameVendorAccountMember m, long refID)
        {
            var result = new Func<GameVendorActionResult<decimal>>(() =>
            {
                return this.gameVendorAccount.GetMemberBalance(m, refID);
            }).CallWithTryCatchEnvelope();

            if (result.Success) return result.Return;

            result.Exception.LogIt(this.gameVendorAccount.AccountName + " GetMemberBalance failed", refTableName: RefTable.Enums.VendorAccountCurrent, refID: refID);
            return new GameVendorActionResult<decimal>(default(decimal), GameVendorAccountExceptionProxyResource.GetMemberBalance);
        }

        public GameVendorActionResult Deposit(GameVendorAccountMember m, decimal amount, long refID)
        {
            var result = new Func<GameVendorActionResult>(() =>
            {
                return this.gameVendorAccount.Deposit(m, amount, refID);
            }).CallWithTryCatchEnvelope();

            if (result.Success) return result.Return;

            result.Exception.LogIt(this.gameVendorAccount.AccountName + " Deposit failed", refTableName: RefTable.Enums.VendorAccountTransfer, refID: refID);
            return new GameVendorActionResult(GameVendorAccountExceptionProxyResource.Deposit);
        }

        public GameVendorActionResult Withdraw(GameVendorAccountMember m, decimal amount, long refID)
        {
            var result = new Func<GameVendorActionResult>(() =>
            {
                return this.gameVendorAccount.Withdraw(m, amount, refID);
            }).CallWithTryCatchEnvelope();

            if (result.Success) return result.Return;

            result.Exception.LogIt(this.gameVendorAccount.AccountName + " Withdraw failed", refTableName: RefTable.Enums.VendorAccountTransfer, refID: refID);
            return new GameVendorActionResult(GameVendorAccountExceptionProxyResource.Withdraw);
        }
    }

    public class GameVendorAccountProviderExceptionInterceptor : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            if (!invocation.TargetType.ImplementedAny(typeof(IGameVendorAccountProvider)))
            {
                throw new InvalidOperationException("GameVendorAccountProviderInterceptor is only for IGameVendorAccountProvider type.");
            }

            invocation.Proceed();
            var type = invocation.ReturnValue.GetType();
            if (typeof(IGameVendorAccount).IsAssignableFrom(type))
            {
                invocation.ReturnValue = new GameVendorAccountExceptionProxy(invocation.ReturnValue as IGameVendorAccount);
            }

            if (typeof(IGameVendorSiteGuider).IsAssignableFrom(type))
            {
                invocation.ReturnValue = new GameVendorSiteGuiderExceptionProxy(invocation.ReturnValue as IGameVendorSiteGuider);
            }

            return;
        }
        
    }

}
