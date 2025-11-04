using System;
using System.Collections.Generic;
using IConnectix.GameCenter.DataModels;

namespace IConnectix.GameCenter
{
    public interface IMemberBalanceRepository
    {
        MemberBalance GetMemberBalance(Member member, VendorAccount account);
        ICollection<MemberBalance> GetMemberBalances(Member member, bool? isMemberTransferable = null, bool? isMemberViewable = null);
        ICollection<MemberBalanceTransaction> GetMemberBalanceTransactions(Member member, DateTime? fromDate = null, DateTime? toDate = null, params string[] accounts);
    }
}
