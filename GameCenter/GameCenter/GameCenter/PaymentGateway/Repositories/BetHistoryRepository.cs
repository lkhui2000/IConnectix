using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.Repositories
{
    public class BetHistoryRepository : IBetHistoryRepository
    {
        public decimal GetAccumulateEligibleAmount(int memberID, DateTime? fromDate = null, DateTime? toDate = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var amounts = (from h in db.BetHistories
                               join v in db.VendorAccounts on h.VendorAccountName equals v.Name
                               where h.MemberID == memberID
                               && (fromDate == null || h.TransactionDate >= DbFunctions.AddMinutes(fromDate, v.TimezoneOffset))
                               && (toDate == null || h.TransactionDate <= DbFunctions.AddMinutes(toDate, v.TimezoneOffset))
                               select h.EligibleStakes).Sum(x => x.Value);
                return amounts;
            }
        }




        public void GetAccumulateAmounts(int memberID, out decimal eligibleStakes, out decimal pendingAmounts, out decimal betAmount, out decimal wonloss, DateTime? fromDate = null, DateTime? toDate = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var amounts = (from h in db.BetHistories
                               join v in db.VendorAccounts on h.VendorAccountName equals v.Name
                               where h.MemberID == memberID
                               && (fromDate == null || h.TransactionDate >= DbFunctions.AddMinutes(fromDate, v.TimezoneOffset))
                               && (toDate == null || h.TransactionDate < DbFunctions.AddMinutes(toDate, v.TimezoneOffset))
                               group h by 0 into g
                               select new
                               {
                                   //Wonloss = g.Sum(x => x.WonLoss),
                                   Wonloss = g.Sum(x => x.BetHistoryStatusCode == "Pending" ? 0: x.WonLoss),
                                   EligibleStakes = g.Sum(x => x.EligibleStakes),
                                   BetAmount = g.Sum(x => x.BetAmount),
                                   Pending = g.Sum(x => x.BetHistoryStatusCode == "Pending" ? x.BetAmount : 0)
                               }).FirstOrDefault();
                pendingAmounts = amounts == null ? 0 : amounts.Pending ?? 0;
                betAmount = amounts == null ? 0 : amounts.BetAmount ?? 0;
                wonloss = amounts == null ? 0 : amounts.Wonloss ?? 0;
                eligibleStakes = amounts == null ? 0 : amounts.EligibleStakes ?? 0;

            }
        }


        public List<VendorAccountBetSummary> GetVendorAccountBetSummary(int memberID, DateTime? fromDate = null, DateTime? toDate = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var summaries = (from h in db.BetHistories
                                 join v in db.VendorAccounts on h.VendorAccountName equals v.Name
                                 where h.MemberID == memberID
                                 && (fromDate == null || h.TransactionDate >= DbFunctions.AddMinutes(fromDate, v.TimezoneOffset))
                                 && (toDate == null || h.TransactionDate <= DbFunctions.AddMinutes(toDate, v.TimezoneOffset))
                                 group h by h.VendorAccountName into g
                                 select new VendorAccountBetSummary()
                                 {
                                     VendorAccountName = g.Key,
                                     BetAmount = g.Sum(x => x.BetAmount),
                                     //WonLoss = g.Sum(x => x.WonLoss),
                                     WonLoss = g.Sum(x => x.BetHistoryStatusCode != "Pending" ? x.WonLoss : 0),
                                     PendingStakes = g.Sum(x => x.BetHistoryStatusCode == "Pending" ? x.BetAmount : 0),
                                     EligibleStakes = g.Sum(x => x.EligibleStakes)
                                 }).ToList();
                return summaries;
            }
        }
    }
}
