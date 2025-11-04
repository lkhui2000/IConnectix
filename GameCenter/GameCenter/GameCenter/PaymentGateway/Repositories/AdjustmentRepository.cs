using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace IConnectix.GameCenter.Repositories
{
    public class AdjustmentRepository : IAdjustmentRepository
    {
        public decimal GetApprovedAdjustmentAmounts(int memberID, DateTime? fromDate = null, DateTime? toDate = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var amounts = (from a in db.Adjustments
                               join s in db.Sites on a.SiteName equals s.Name
                               where a.AdjustmentStatusCode == "Approved"
                               && a.MemberID == memberID
                               && (fromDate == null || a.CreatedDate >= DbFunctions.AddMinutes(fromDate, s.TimezoneOffset))
                               && (toDate == null || a.CreatedDate <= DbFunctions.AddMinutes(toDate, s.TimezoneOffset))
                               select a.Amount).DefaultIfEmpty().Sum();
                return amounts;
            }
        }


        public ICollection<Adjustment> GetAdjustments(int memberID, DateTime? fromDate = null, DateTime? toDate = null, params string[] statuses)
        {
            using (var db = new GameCenterDBContext())
            {
                var adjs = (from a in db.Adjustments
                            .Include(x => x.AdjustmentStatus)
                            join s in db.Sites on a.SiteName equals s.Name
                            where (statuses.Count() == 0 || statuses.Any(x => x == a.AdjustmentStatusCode))
                            && a.MemberID == memberID
                            && (fromDate == null || a.CreatedDate >= DbFunctions.AddMinutes(fromDate, s.TimezoneOffset))
                            && (toDate == null || a.CreatedDate <= DbFunctions.AddMinutes(toDate, s.TimezoneOffset))
                            select a);
                return adjs.ToList();
            }
        }
    }
}
