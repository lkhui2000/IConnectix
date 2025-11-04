using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using IConnectix.CommonLibrary.Extensions;
using IConnectix.GameCenter.DataModels;
using IConnectix.GameCenter.Extensions;
using System.Web.Mvc;
using IConnectix.CommonLibrary.IPServices;

namespace IConnectix.GameCenter
{

    public static class MVPIPExtensions
    {
        public static void RecordIP(this Controller controller, string actionCode)
        {
            var context = controller.HttpContext.ApplicationInstance.Context;
            var ip = context.GetRequesterIP();
            var member = controller.GetCurrentMember();
            var ipkeeper = GetIPKeeper();
            if (ipkeeper != null && member != null)
                ipkeeper.SaveIPRecord(ip, member.ID, actionCode);
        }

        public static void RecordIP(this Controller controller, Member member, string actionCode)
        {
            if (member != null)
                controller.RecordIP(member.ID, actionCode);
        }

        public static void RecordIP(this Controller controller,  int memberID, string actionCode)
        {
            var context = controller.HttpContext.ApplicationInstance.Context;
            var ip = context.GetRequesterIP();

            var ipkeeper = GetIPKeeper();
            ipkeeper.SaveIPRecord(ip, memberID, actionCode);
        }

        public static void RecordLoginIP(this Controller controller)
        {
            controller.RecordIP("Login");
        }

        public static void RecordLoginIP(this Controller controller, Member member)
        {
            controller.RecordIP(member, "Login");
        }
        public static void RecordLoginIP(this Controller controller, int memberID)
        {
            controller.RecordIP(memberID, "Login");
        }

        public static void RecordDepositIP(this Controller controller)
        {
            controller.RecordIP("Deposit");
        }

        public static void RecordWithdrawIP(this Controller controller)
        {
            controller.RecordIP("Withdraw");
        }

        public static void RecordTransferIP(this Controller controller)
        {
            controller.RecordIP("Transfer");
        }

        public static void RecordAccessGameIP(this Controller controller, string vendorAccountName)
        {
            controller.RecordIP("AccessGame." + vendorAccountName);
        }

        public static void RecordRegisteredIP(this Controller controller, int memberID)
        {
            controller.RecordIP(memberID, "Registered");
        }

        public static void RecordRegisteredIP(this Controller controller)
        {
            controller.RecordIP("Registered");
        }
 

        private static IIPKeeper GetIPKeeper()
        {
            return DependencyResolver.Current.GetService<IIPKeeper>();
        }
    }

    public interface IIPKeeper
    {
        void SaveIPRecord(string ip, int memberID, string actionCode);
    }

    public class IPKeeper : IIPKeeper
    {
        public IIPRepository IPRepository { get; set; }

        public IIPServicer IPServicer { get; set; }

        private void SaveOrUpdateIP(string ipAddress) 
        {
            var check = new Func<bool>(() =>
            {
                return !this.IPRepository.IPNotExistsOrExpiring(ipAddress, TimeSpan.FromDays(30));
            });


            if (!check.GetCache(ipAddress, TimeSpan.FromDays(2)))
            {
                IP ip = new IP() { Address = ipAddress }; 
                if (this.IPServicer != null && !string.IsNullOrEmpty(ipAddress)) {
                    var ipInfo = this.IPServicer.GetInfo(ipAddress);
                    ip.IPServicerName = this.IPServicer.Name;
                    ip.Country = ipInfo.Country;
                    ip.City = ipInfo.City;
                    ip.Region = ipInfo.Region;
                    ip.RawData = ipInfo.JSON;
                }
                var result = this.IPRepository.AddIP(ip);
                //var result = this.IPRepository.AddIP(new IP() { Address = ip });
                if (!result.Success && result.Exception != null)
                {
                    result.Exception.LogIt("Save IP failed");
                }
                check.ClearCache(ipAddress);
            }
        }

        private void SaveOrUpdateIPAction(string action)
        {
            var check = new Func<bool>(() =>
            {
                return this.IPRepository.IPActionExists(action);
            });

            if (!check.GetCache(action, TimeSpan.FromDays(1)))
            {
                var result = this.IPRepository.AddIPAction(new IPAction() { Code = action, Name = action });
                if (!result.Success && result.Exception != null)
                {
                    result.Exception.LogIt("Save IPAction failed");
                }
                check.ClearCache(action);
            }
        }

        public void SaveIPRecord(string ip, int memberID, string actionCode)
        {
            this.SaveOrUpdateIP(ip);
            this.SaveOrUpdateIPAction(actionCode);

            var result = this.IPRepository.AddIPRecord(new IPRecord() { IPAddress = ip, IPActionCode = actionCode, MemberID = memberID });
            if (!result.Success && result.Exception != null) {
                result.Exception.LogIt("Save IP Record failed");
            }
        }

         

        
    }
}
