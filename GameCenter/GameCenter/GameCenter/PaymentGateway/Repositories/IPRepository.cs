using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IConnectix.CommonLibrary.Extensions;

namespace IConnectix.GameCenter.Repositories
{
    public class IPRepository : IIPRepository
    {
        public Result AddIPRecord(IPRecord record)
        {
            var action = new Action(() =>
            {
                using (var c = new GameCenterDBContext())
                {
                    c.IPRecords.Attach(record);
                    c.IPRecords.Add(record);
                    c.SaveChanges();
                }
            });

            var saved = action.CallWithTryCatchEnvelope();
            if (!saved.Success)
                return new Result(saved.Exception);
            return Result.ReturnSuccess();
        }

        //public bool IPExists(string ipAddress)
        //{
        //    using (var c = new GameCenterDBContext())
        //    {
        //        return c.IPs.Find(ipAddress) != null;
        //    }
        //}

        public Result AddIP(IP ip)
        {
            //var check = new Func<bool>(() =>
            //{
            //    return this.IPExists(ip.Address);
            //});

            var action = new Action(() => {
                using (var c = new GameCenterDBContext())
                {
                    c.IPs.Attach(ip);
                    c.IPs.Add(ip);
                    c.SaveChanges();
                }
            });

            var saved = action.CallWithTryCatchEnvelope();
            if (!saved.Success)
                return new Result(saved.Exception);
            return Result.ReturnSuccess();
        }


        public bool IPActionExists(string code)
        {
            using (var c = new GameCenterDBContext())
            {
                return c.IPActions.Find(code) != null;
            }
        }

        public Result AddIPAction(IPAction action)
        {
            var act = new Action(() =>
            {
                using (var c = new GameCenterDBContext())
                {
                    c.IPActions.Attach(action);
                    c.IPActions.Add(action);
                    c.SaveChanges();
                }
            });

            var saved = act.CallWithTryCatchEnvelope();
            if (!saved.Success)
                return new Result(saved.Exception);
            return Result.ReturnSuccess();
        }


        public bool IPNotExistsOrExpiring(string ipAddress, TimeSpan timeSpan)
        {
            using (var c = new GameCenterDBContext())
            {
                var ip = c.IPs.Find(ipAddress);

                return ip == null || DateTime.UtcNow - (ip.UpdatedDate ?? DateTime.UtcNow) > timeSpan;
            }
        }
    }
}
