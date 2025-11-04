using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using IConnectix.GameCenter.DataModels;
using System.Data.Entity;

namespace IConnectix.GameCenter.Repositories
{
    public class MemberBalanceRepository : IMemberBalanceRepository
    {
        public MemberBalance GetMemberBalance(Member member, VendorAccount account)
        {
            using (var db = new GameCenterDBContext())
            {
                var balances = from b in db.MemberBalances
                                   .Include(x => x.Currency)
                                   .Include(x => x.Site)
                                   .Include(x => x.VendorAccount)
                                   .Include(x => x.Member)
                               where b.MemberID == member.ID && b.VendorAccountName == account.Name
                               select b;
                return balances.FirstOrDefault();
            }
        }

        public ICollection<MemberBalance> GetMemberBalances(Member member, bool? isMemberTransferable = null, bool? isMemberViewable = null)
        {
            using (var db = new GameCenterDBContext())
            {
                var balances = from b in db.MemberBalances
                                   .Include(x => x.Currency)
                                   .Include(x => x.Site)
                                   .Include(x => x.VendorAccount)
                                   .Include(x => x.Member)
                               where b.MemberID == member.ID
                               && (isMemberTransferable == null || b.VendorAccount.IsMemberTransferable == isMemberTransferable)
                               && (isMemberViewable == null || b.VendorAccount.IsMemberViewable == isMemberViewable)
                               select b;
                return balances.ToList();
            }
        }


        public ICollection<MemberBalanceTransaction> GetMemberBalanceTransactions(Member member, DateTime? fromDate = null, DateTime? toDate = null, params string[] accounts)
        {
            using (var db = new GameCenterDBContext())
            {
                var transactions = from b in db.MemberBalanceTransactions
                                   .Include(x => x.Site)
                                   .Include(x => x.VendorAccountCredit)
                                   .Include(x => x.VendorAccountDebit)
                                   .Include(x => x.Member)
                                   .Include(x => x.Currency)
                               where b.MemberID == member.ID
                               && (fromDate == null || b.TransactionDate >= DbFunctions.AddMinutes(fromDate, b.Site.TimezoneOffset))
                               && (toDate == null || b.TransactionDate <= DbFunctions.AddMinutes(toDate, b.Site.TimezoneOffset))
                               && (accounts.Count() == 0 || accounts.Any(y => y == b.VendorAccountNameCredit || y == b.VendorAccountNameDebit))
                               select b;
                return transactions.ToList();
            }
        }
    }
}
